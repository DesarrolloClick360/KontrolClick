using System.Text.Json;
using KontrolBot.Contracts.Enums;
using KontrolBot.Infrastructure.Multiempresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure.WhatsApp;

/// <summary>
/// Trabaja la bandeja de webhooks en segundo plano: enruta cada cambio a su empresa y chatbot
/// por el phone_number_id. Si algo falla reintenta con espera creciente (30 s, 1, 2, 4 min) y
/// al quinto intento lo marca como fallido para revisarlo a mano.
/// </summary>
internal sealed class ProcesadorWebhooks(
    IServiceScopeFactory scopes,
    ColaWebhooks cola,
    TimeProvider reloj,
    ILogger<ProcesadorWebhooks> log) : BackgroundService
{
    private const int MaximoIntentos = 5;
    private const int TamanoLote = 20;
    private static readonly TimeSpan Sondeo = TimeSpan.FromSeconds(15);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        log.LogInformation("Procesador de webhooks de WhatsApp iniciado.");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await ProcesarLoteAsync(stoppingToken) == 0)
                {
                    await cola.EsperarAsync(Sondeo, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Error de infraestructura (ej. base caída): se espera y se vuelve a intentar, sin tumbar la Api.
                log.LogError(ex, "Error al leer la bandeja de webhooks.");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    private async Task<int> ProcesarLoteAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var catalogo = scope.ServiceProvider.GetRequiredService<CatalogoDbContext>();
        var ahora = reloj.GetUtcNow().UtcDateTime;

        var eventos = await catalogo.EventosWebhook
            .Where(e => e.Estado == EstadoEventoWebhook.Pendiente && e.ProximoIntentoEn <= ahora)
            .OrderBy(e => e.Id)
            .Take(TamanoLote)
            .ToListAsync(ct);

        foreach (var evento in eventos)
        {
            try
            {
                var procesado = await DespacharAsync(catalogo, evento.Payload, ct);
                evento.Estado = procesado ? EstadoEventoWebhook.Procesado : EstadoEventoWebhook.Descartado;
                evento.ProcesadoEn = reloj.GetUtcNow().UtcDateTime;
                evento.UltimoError = null;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                evento.Intentos++;
                evento.UltimoError = Normalizar.Recortar(ex.ToString(), 2000);
                if (evento.Intentos >= MaximoIntentos)
                {
                    evento.Estado = EstadoEventoWebhook.Fallido;
                    log.LogError(ex, "Webhook {EventoId} falló {Intentos} veces: queda como fallido.", evento.Id, evento.Intentos);
                }
                else
                {
                    evento.ProximoIntentoEn = reloj.GetUtcNow().UtcDateTime.AddSeconds(30 * Math.Pow(2, evento.Intentos - 1));
                    log.LogWarning(ex, "Webhook {EventoId} falló (intento {Intentos}); se reintenta luego.", evento.Id, evento.Intentos);
                }
            }

            await catalogo.SaveChangesAsync(ct);
        }

        return eventos.Count;
    }

    /// <summary>true si al menos un cambio se entregó a una empresa; false si no había nada que hacer (se descarta).</summary>
    private async Task<bool> DespacharAsync(CatalogoDbContext catalogo, string payload, CancellationToken ct)
    {
        NotificacionMeta? notificacion;
        try
        {
            notificacion = JsonSerializer.Deserialize<NotificacionMeta>(payload);
        }
        catch (JsonException ex)
        {
            log.LogWarning(ex, "Webhook con JSON inválido: descartado.");
            return false;
        }

        if (notificacion?.Objeto != "whatsapp_business_account")
        {
            return false;
        }

        var entregado = false;
        foreach (var cambio in notificacion.Entradas.SelectMany(e => e.Cambios))
        {
            var phoneNumberId = cambio.Valor?.Metadatos?.PhoneNumberId;
            if (cambio.Campo != "messages" || cambio.Valor is null || phoneNumberId is null)
            {
                continue;
            }

            var ruta = await catalogo.EnrutamientosNumero
                .AsNoTracking()
                .Where(r => r.PhoneNumberId == phoneNumberId && r.Activo)
                .Select(r => new { r.EmpresaId, r.ChatbotId })
                .FirstOrDefaultAsync(ct);
            if (ruta is null)
            {
                log.LogWarning("Webhook para el número {PhoneNumberId}, que no está asignado a ninguna empresa.", phoneNumberId);
                continue;
            }

            await using var scopeEmpresa = scopes.CreateAsyncScope();
            var resolutor = scopeEmpresa.ServiceProvider.GetRequiredService<ResolutorEmpresa>();
            if (!await resolutor.EstablecerPorIdAsync(ruta.EmpresaId, ct))
            {
                log.LogWarning("La empresa {EmpresaId} está suspendida o vencida: no se procesan sus mensajes.", ruta.EmpresaId);
                continue;
            }

            var procesador = scopeEmpresa.ServiceProvider.GetRequiredService<ProcesadorMensajes>();
            await procesador.ProcesarAsync(ruta.ChatbotId, cambio.Valor, ct);
            entregado = true;
        }

        return entregado;
    }
}
