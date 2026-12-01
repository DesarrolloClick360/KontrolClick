using System.Globalization;
using System.Text.Json;
using KontrolBot.Application.Abstracciones;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Bot;
using KontrolBot.Domain.Entities.Chatbots;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure.WhatsApp;

/// <summary>
/// Procesa lo que llegó para UN chatbot de UNA empresa (ya establecida en el scope):
/// estados de entrega, mensajes entrantes, respuesta del bot y derivación a agentes.
/// Idempotente: un mensaje que ya existe (mismo wamid) se ignora, así que los reintentos de Meta no duplican nada.
/// </summary>
internal sealed class ProcesadorMensajes(
    EmpresaDbContext db,
    IContextoEmpresa contexto,
    IProtectorSecretos protector,
    ClienteWhatsApp whatsapp,
    TimeProvider reloj,
    ILogger<ProcesadorMensajes> log)
{
    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    public async Task ProcesarAsync(int chatbotId, ValorMeta valor, CancellationToken ct)
    {
        var bot = await db.Chatbots
            .Include(c => c.Canal)
            .Include(c => c.Opciones)
            .FirstOrDefaultAsync(c => c.Id == chatbotId && c.Activo, ct);
        if (bot?.Canal is null)
        {
            log.LogWarning("Empresa {Empresa}: el chatbot {ChatbotId} no existe, está inactivo o no tiene canal.", contexto.Codigo, chatbotId);
            return;
        }

        foreach (var estado in valor.Estados)
        {
            await ActualizarEstadoAsync(estado, ct);
        }

        foreach (var mensaje in valor.Mensajes)
        {
            await ProcesarMensajeAsync(bot, valor.Contactos, mensaje, ct);
        }
    }

    // ------------------------------------------------------------------ Entrantes

    private async Task ProcesarMensajeAsync(Chatbot bot, List<ContactoMeta> contactos, MensajeMeta m, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(m.Id) || await db.Mensajes.AnyAsync(x => x.ExternalId == m.Id, ct))
        {
            return; // Duplicado: Meta reintenta los webhooks.
        }

        var contacto = contactos.FirstOrDefault(c => (c.WaId is not null && c.WaId == m.De) || (c.UserId is not null && c.UserId == m.DeUserId))
            ?? contactos.FirstOrDefault();
        var telefono = ComoE164(m.De ?? contacto?.WaId);
        var bsuid = m.DeUserId ?? contacto?.UserId;
        if (telefono is null && bsuid is null)
        {
            log.LogWarning("Mensaje {Wamid} sin número ni BSUID: ignorado.", m.Id);
            return;
        }

        var cliente = await BuscarOCrearClienteAsync(telefono, bsuid, contacto?.Perfil?.Nombre, ct);
        var fecha = DesdeUnix(m.Timestamp) ?? Ahora;

        var conversacion = await db.Conversaciones
            .FirstOrDefaultAsync(c => c.ChatbotId == bot.Id && c.ClienteId == cliente.Id && c.Estado != EstadoConversacion.Cerrada, ct);
        var nueva = conversacion is null;
        conversacion ??= NuevaConversacion(bot.Id, cliente, fecha);

        var (tipo, contenido) = Interpretar(m);
        db.Mensajes.Add(new Mensaje
        {
            Conversacion = conversacion,
            ExternalId = m.Id,
            Direccion = DireccionMensaje.Entrante,
            Remitente = RemitenteTipo.Cliente,
            Tipo = tipo,
            Contenido = contenido,
            MediaMimeType = Media(m)?.MimeType,
            NombreArchivo = Media(m)?.NombreArchivo,
            Latitud = m.Ubicacion?.Latitud,
            Longitud = m.Ubicacion?.Longitud,
            MetadataJson = JsonSerializer.Serialize(m),
            Estado = EstadoEntrega.Entregado,
            CreadoEn = fecha,
        });

        conversacion.UltimoMensajeEn = fecha;
        conversacion.UltimoMensajeClienteEn = fecha;
        conversacion.UltimoMensajeResumen = Normalizar.Recortar(contenido ?? $"[{tipo}]", 200);
        conversacion.MensajesNoLeidos++;
        await db.SaveChangesAsync(ct);

        // Con agente asignado o en espera, el bot no interviene: lo atiende una persona.
        if (conversacion.Estado != EstadoConversacion.Bot)
        {
            return;
        }

        var entrada = new EntradaBot(
            m.Texto?.Cuerpo ?? m.Boton?.Texto,
            m.Interactivo?.RespuestaBoton?.Id ?? m.Interactivo?.RespuestaLista?.Id,
            nueva,
            HoraLocal());
        await EjecutarAsync(bot, conversacion, cliente, MotorBot.Decidir(bot, entrada), ct);
    }

    private Conversacion NuevaConversacion(int chatbotId, Cliente cliente, DateTime fecha)
    {
        // El cliente ya está guardado (BuscarOCrearClienteAsync), así que su Id es real.
        var conversacion = new Conversacion { ChatbotId = chatbotId, ClienteId = cliente.Id, Estado = EstadoConversacion.Bot, IniciadaEn = fecha };
        db.Conversaciones.Add(conversacion);
        return conversacion;
    }

    private async Task<Cliente> BuscarOCrearClienteAsync(string? telefono, string? bsuid, string? nombre, CancellationToken ct)
    {
        Cliente? cliente = null;
        if (bsuid is not null)
        {
            cliente = await db.Clientes.FirstOrDefaultAsync(c => c.IdentificadorWhatsApp == bsuid, ct);
        }

        if (cliente is null && telefono is not null)
        {
            cliente = await db.Clientes.FirstOrDefaultAsync(c => c.Telefono == telefono, ct);
        }

        if (cliente is null)
        {
            cliente = new Cliente
            {
                Nombre = Normalizar.Recortar(string.IsNullOrWhiteSpace(nombre) ? telefono ?? bsuid! : nombre.Trim(), 150)!,
                Telefono = telefono,
                IdentificadorWhatsApp = bsuid,
                // BSUID ("PA.123…") → prefijo del teléfono (+507…) → país de la empresa.
                Pais = PaisDeBsuid(bsuid) ?? CodigosIso.PaisPorTelefono(telefono) ?? contexto.Pais,
                CreadoPorBot = true,
            };
            db.Clientes.Add(cliente);
            await db.SaveChangesAsync(ct);
            return cliente;
        }

        // Completa lo que faltaba: el mismo cliente puede llegar primero con número y después con BSUID.
        cliente.Telefono ??= telefono;
        cliente.IdentificadorWhatsApp ??= bsuid;
        return cliente;
    }

    // ------------------------------------------------------------------ Respuesta del bot

    private async Task EjecutarAsync(Chatbot bot, Conversacion conversacion, Cliente cliente, IReadOnlyList<AccionBot> acciones, CancellationToken ct)
    {
        var canal = new CanalEnvio(bot.Canal!.PhoneNumberId!, protector.Descifrar(bot.Canal.AccessTokenCifrado!), bot.Canal.ApiVersion);
        var destino = new DestinoWhatsApp(cliente.Telefono, cliente.IdentificadorWhatsApp);

        foreach (var accion in acciones)
        {
            switch (accion)
            {
                case ResponderTexto texto:
                    Registrar(conversacion, TipoMensaje.Texto, texto.Texto,
                        await whatsapp.EnviarTextoAsync(canal, destino, texto.Texto, ct));
                    break;

                case MostrarMenu menu:
                    var resumen = menu.Cuerpo + Environment.NewLine + string.Join(Environment.NewLine, menu.Opciones.Select((o, i) => $"{i + 1}. {o.Titulo}"));
                    Registrar(conversacion, TipoMensaje.Interactivo, resumen,
                        await whatsapp.EnviarMenuAsync(canal, destino, menu.Cuerpo, menu.Opciones, ct));
                    break;

                case DerivarAAgente derivar:
                    await DerivarAsync(conversacion, derivar.EquipoId, ct);
                    break;
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private void Registrar(Conversacion conversacion, TipoMensaje tipo, string contenido, ResultadoEnvio resultado)
    {
        var ahora = Ahora;
        db.Mensajes.Add(new Mensaje
        {
            Conversacion = conversacion,
            ExternalId = resultado.ExternalId,
            Direccion = DireccionMensaje.Saliente,
            Remitente = RemitenteTipo.Bot,
            Tipo = tipo,
            Contenido = contenido,
            Estado = resultado.Exito ? EstadoEntrega.Enviado : EstadoEntrega.Fallido,
            ErrorDetalle = Normalizar.Recortar(resultado.Error, 500),
            EnviadoEn = resultado.Exito ? ahora : null,
        });
        conversacion.UltimoMensajeEn = ahora;
        conversacion.UltimoMensajeResumen = Normalizar.Recortar(contenido, 200);
    }

    /// <summary>Asigna al agente disponible del equipo con menos conversaciones; si no hay, queda en espera.</summary>
    private async Task DerivarAsync(Conversacion conversacion, int? equipoId, CancellationToken ct)
    {
        conversacion.EquipoId = equipoId;

        var agente = await db.Usuarios
            .Where(u => u.Activo && u.EsAgente && u.Disponible
                && (equipoId == null || db.UsuariosEquipos.Any(ue => ue.UsuarioId == u.Id && ue.EquipoId == equipoId)))
            .Select(u => new
            {
                u.Id,
                u.CapacidadMaxima,
                Carga = db.Conversaciones.Count(c => c.AgenteAsignadoId == u.Id && c.Estado == EstadoConversacion.Agente),
            })
            .Where(a => a.Carga < a.CapacidadMaxima)
            .OrderBy(a => a.Carga)
            .FirstOrDefaultAsync(ct);

        if (agente is null)
        {
            conversacion.Estado = EstadoConversacion.EsperandoAgente;
            return;
        }

        conversacion.Estado = EstadoConversacion.Agente;
        conversacion.AgenteAsignadoId = agente.Id;
    }

    // ------------------------------------------------------------------ Estados de entrega

    private async Task ActualizarEstadoAsync(EstadoMeta e, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(e.Id))
        {
            return;
        }

        var mensaje = await db.Mensajes.FirstOrDefaultAsync(x => x.ExternalId == e.Id, ct);
        if (mensaje is null)
        {
            return;
        }

        var fecha = DesdeUnix(e.Timestamp) ?? Ahora;
        switch (e.Estado)
        {
            case "sent":
                Avanzar(mensaje, EstadoEntrega.Enviado);
                mensaje.EnviadoEn ??= fecha;
                break;
            case "delivered":
                Avanzar(mensaje, EstadoEntrega.Entregado);
                mensaje.EntregadoEn ??= fecha;
                break;
            case "read":
                Avanzar(mensaje, EstadoEntrega.Leido);
                mensaje.LeidoEn ??= fecha;
                break;
            case "failed":
                mensaje.Estado = EstadoEntrega.Fallido;
                var error = e.Errores.FirstOrDefault();
                mensaje.ErrorDetalle = Normalizar.Recortar(
                    error is null ? "Falló el envío." : $"{error.Codigo}: {error.Titulo} {error.Datos?.Detalle}".Trim(), 500);
                break;
        }

        await db.SaveChangesAsync(ct);
    }

    /// <summary>Los estados pueden llegar desordenados: solo se avanza (enviado → entregado → leído), nunca se retrocede.</summary>
    private static void Avanzar(Mensaje mensaje, EstadoEntrega nuevo)
    {
        if (mensaje.Estado != EstadoEntrega.Fallido && nuevo > mensaje.Estado)
        {
            mensaje.Estado = nuevo;
        }
    }

    // ------------------------------------------------------------------ Apoyo

    private static (TipoMensaje Tipo, string? Contenido) Interpretar(MensajeMeta m) => m.Tipo switch
    {
        "text" => (TipoMensaje.Texto, m.Texto?.Cuerpo),
        "interactive" => (TipoMensaje.Interactivo, m.Interactivo?.RespuestaBoton?.Titulo ?? m.Interactivo?.RespuestaLista?.Titulo),
        "button" => (TipoMensaje.Interactivo, m.Boton?.Texto),
        "image" or "sticker" => (TipoMensaje.Imagen, Media(m)?.Leyenda),
        "document" => (TipoMensaje.Documento, Media(m)?.Leyenda ?? Media(m)?.NombreArchivo),
        "audio" => (TipoMensaje.Audio, null),
        "video" => (TipoMensaje.Video, Media(m)?.Leyenda),
        "location" => (TipoMensaje.Ubicacion, m.Ubicacion?.Nombre ?? m.Ubicacion?.Direccion),
        "contacts" => (TipoMensaje.Contacto, null),
        _ => (TipoMensaje.Texto, $"[Tipo de mensaje no soportado: {m.Tipo}]"),
    };

    private static MediaMeta? Media(MensajeMeta m) => m.Imagen ?? m.Sticker ?? m.Documento ?? m.Audio ?? m.Video;

    private TimeOnly HoraLocal()
    {
        var zona = TimeZoneInfo.FindSystemTimeZoneById(contexto.ZonaHoraria);
        return TimeOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(Ahora, zona));
    }

    private static string? ComoE164(string? waId)
    {
        if (string.IsNullOrWhiteSpace(waId))
        {
            return null;
        }

        var digitos = new string(waId.Where(char.IsAsciiDigit).ToArray());
        return digitos.Length is >= 8 and <= 15 ? "+" + digitos : null;
    }

    /// <summary>El BSUID empieza con el país: "GT.1349…".</summary>
    private static string? PaisDeBsuid(string? bsuid) =>
        bsuid is { Length: > 3 } && bsuid[2] == '.' && char.IsAsciiLetterUpper(bsuid[0]) && char.IsAsciiLetterUpper(bsuid[1])
            ? bsuid[..2]
            : null;

    private static DateTime? DesdeUnix(string? segundos) =>
        long.TryParse(segundos, NumberStyles.None, CultureInfo.InvariantCulture, out var valor)
            ? DateTimeOffset.FromUnixTimeSeconds(valor).UtcDateTime
            : null;
}
