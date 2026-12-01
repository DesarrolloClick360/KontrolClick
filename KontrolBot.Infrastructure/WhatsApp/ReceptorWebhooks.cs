using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using KontrolBot.Application.Mensajeria;
using KontrolBot.Domain.Entities.Plataforma;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure.WhatsApp;

/// <summary>
/// Recibe webhooks de Meta. Falla cerrado: sin App Secret configurado o con firma inválida, no se acepta nada.
/// No procesa aquí: guarda en la bandeja y responde rápido para que Meta no reintente.
/// </summary>
internal sealed class ReceptorWebhooks(
    CatalogoDbContext catalogo,
    ColaWebhooks cola,
    IConfiguration configuracion,
    TimeProvider reloj,
    ILogger<ReceptorWebhooks> log) : IReceptorWebhooks
{
    private const string PrefijoFirma = "sha256=";

    public string? VerificarSuscripcion(string? modo, string? tokenVerificacion, string? desafio)
    {
        var esperado = configuracion["WhatsApp:VerifyToken"];
        if (modo == "subscribe"
            && !string.IsNullOrEmpty(esperado)
            && tokenVerificacion is not null
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(tokenVerificacion), Encoding.UTF8.GetBytes(esperado)))
        {
            log.LogInformation("Webhook de WhatsApp verificado por Meta.");
            return desafio;
        }

        log.LogWarning("Verificación de webhook rechazada (modo {Modo}).", modo);
        return null;
    }

    public async Task<bool> RecibirAsync(byte[] cuerpo, string? firma, CancellationToken ct)
    {
        if (!FirmaValida(cuerpo, firma))
        {
            log.LogWarning("Webhook con firma inválida o ausente: descartado.");
            return false;
        }

        var ahora = reloj.GetUtcNow().UtcDateTime;
        catalogo.EventosWebhook.Add(new EventoWebhook
        {
            Proveedor = "meta",
            PhoneNumberId = ExtraerPhoneNumberId(cuerpo),
            Payload = Encoding.UTF8.GetString(cuerpo),
            RecibidoEn = ahora,
            ProximoIntentoEn = ahora,
        });
        await catalogo.SaveChangesAsync(ct);
        cola.Avisar();
        return true;
    }

    private bool FirmaValida(byte[] cuerpo, string? firma)
    {
        var secreto = configuracion["WhatsApp:AppSecret"];
        if (string.IsNullOrEmpty(secreto))
        {
            log.LogError("Falta WhatsApp:AppSecret: no se puede validar ningún webhook.");
            return false;
        }

        if (string.IsNullOrEmpty(firma) || !firma.StartsWith(PrefijoFirma, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        byte[] recibida;
        try
        {
            recibida = Convert.FromHexString(firma[PrefijoFirma.Length..]);
        }
        catch (FormatException)
        {
            return false;
        }

        var calculada = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secreto), cuerpo);
        return CryptographicOperations.FixedTimeEquals(calculada, recibida);
    }

    private static string? ExtraerPhoneNumberId(byte[] cuerpo)
    {
        try
        {
            using var documento = JsonDocument.Parse(cuerpo);
            foreach (var entrada in documento.RootElement.GetProperty("entry").EnumerateArray())
            {
                foreach (var cambio in entrada.GetProperty("changes").EnumerateArray())
                {
                    if (cambio.TryGetProperty("value", out var valor)
                        && valor.TryGetProperty("metadata", out var metadatos)
                        && metadatos.TryGetProperty("phone_number_id", out var id))
                    {
                        return id.GetString();
                    }
                }
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            // Solo es un dato de apoyo: si no se puede leer, el procesador lo resuelve.
        }

        return null;
    }
}
