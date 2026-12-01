using KontrolBot.Application.Abstracciones;
using KontrolBot.Application.Conversaciones;
using KontrolBot.Contracts.Conversaciones;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Infrastructure.Administracion;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Seguridad;
using KontrolBot.Infrastructure.WhatsApp;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Conversaciones;

/// <summary>
/// Bandeja de agentes. Las reglas (quién responde, ventana de 24 h, transiciones de estado) están en
/// <see cref="Conversacion"/>; aquí se orquesta base de datos, WhatsApp y auditoría.
/// </summary>
internal sealed class ServicioBandeja(
    EmpresaDbContext db,
    IUsuarioActual actual,
    IProtectorSecretos protector,
    ClienteWhatsApp whatsapp,
    TimeProvider reloj) : IServicioBandeja
{
    private const int MaximoLista = 200;
    private const int MaximoMensajes = 100;

    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    private int UsuarioId =>
        actual.UsuarioId ?? throw new InvalidOperationException("La bandeja requiere un usuario autenticado.");

    // ------------------------------------------------------------------ Consultas

    public async Task<IReadOnlyList<ConversacionResumenDto>> ListarAsync(FiltroBandeja filtro, CancellationToken ct)
    {
        var consulta = db.Conversaciones.AsNoTracking();

        if (filtro.Estado is { } estado)
        {
            consulta = consulta.Where(c => c.Estado == estado);
        }
        else if (!filtro.IncluirCerradas)
        {
            consulta = consulta.Where(c => c.Estado != EstadoConversacion.Cerrada);
        }

        if (filtro.EquipoId is { } equipoId)
        {
            consulta = consulta.Where(c => c.EquipoId == equipoId);
        }

        if (filtro.SoloMias)
        {
            var usuarioId = UsuarioId;
            consulta = consulta.Where(c => c.AgenteAsignadoId == usuarioId);
        }

        var ordenada = consulta
            .OrderByDescending(c => c.UltimoMensajeEn ?? c.IniciadaEn)
            .Take(Math.Clamp(filtro.Cantidad, 1, MaximoLista));
        return await Proyectar(ordenada).ToListAsync(ct);
    }

    public Task<ConversacionResumenDto?> ObtenerAsync(int id, CancellationToken ct) =>
        Proyectar(db.Conversaciones.AsNoTracking().Where(c => c.Id == id)).FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<MensajeDto>?> MensajesAsync(int id, long? antesDeId, int cantidad, CancellationToken ct)
    {
        if (!await db.Conversaciones.AnyAsync(c => c.Id == id, ct))
        {
            return null;
        }

        var consulta = db.Mensajes.AsNoTracking().Where(m => m.ConversacionId == id);
        if (antesDeId is { } limite)
        {
            consulta = consulta.Where(m => m.Id < limite);
        }

        var pagina = await consulta
            .OrderByDescending(m => m.Id)
            .Take(Math.Clamp(cantidad, 1, MaximoMensajes))
            .Select(m => new MensajeDto(
                m.Id,
                m.Direccion,
                m.Remitente,
                db.Usuarios.Where(u => u.Id == m.AgenteId).Select(u => u.Nombres + " " + u.Apellidos).FirstOrDefault(),
                m.Tipo,
                m.Contenido,
                m.Estado,
                m.ErrorDetalle,
                m.CreadoEn))
            .ToListAsync(ct);

        pagina.Reverse(); // del más viejo al más nuevo, como se lee un chat
        return pagina;
    }

    public async Task<bool> MarcarLeidaAsync(int id, CancellationToken ct) =>
        await db.Conversaciones.Where(c => c.Id == id).ExecuteUpdateAsync(s => s.SetProperty(c => c.MensajesNoLeidos, 0), ct) > 0;

    // ------------------------------------------------------------------ Asignación

    public async Task<ConversacionResumenDto?> TomarAsync(int id, CancellationToken ct)
    {
        var conversacion = await db.Conversaciones.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (conversacion is null)
        {
            return null;
        }

        var usuarioId = UsuarioId;
        var yaEraSuya = conversacion.Estado == EstadoConversacion.Agente && conversacion.AgenteAsignadoId == usuarioId;
        conversacion.Tomar(usuarioId);
        conversacion.MarcarLeida();
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Conversaciones, "Tomar conversación", nameof(Conversacion), id);
        await GuardarAsync(ct);

        // Saludo al cliente para que sepa que ya lo atiende una persona.
        // Es cortesía: si no se puede enviar (canal sin configurar), la conversación igual queda tomada.
        if (!yaEraSuya && conversacion.VentanaAbierta(Ahora))
        {
            var nombre = string.IsNullOrWhiteSpace(actual.Nombre) ? "un asesor" : actual.Nombre;
            try
            {
                await EnviarYRegistrarAsync(conversacion, $"Hola, te atiende {nombre}. ¿En qué te puedo ayudar?", RemitenteTipo.Agente, usuarioId, ct);
            }
            catch (ReglaNegocioException)
            {
                // Sin canal: no hay a dónde enviar el saludo.
            }
        }

        return await ObtenerAsync(id, ct);
    }

    public async Task<ConversacionResumenDto?> TomarSiguienteAsync(CancellationToken ct)
    {
        var usuarioId = UsuarioId;
        var equipos = await db.UsuariosEquipos.Where(ue => ue.UsuarioId == usuarioId).Select(ue => ue.EquipoId).ToListAsync(ct);

        // Sin equipos asignados (empresa chica): puede tomar cualquiera en espera.
        var siguiente = await db.Conversaciones
            .Where(c => c.Estado == EstadoConversacion.EsperandoAgente
                && (equipos.Count == 0 || c.EquipoId == null || equipos.Contains(c.EquipoId.Value)))
            .OrderBy(c => c.UltimoMensajeClienteEn ?? c.IniciadaEn)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(ct);

        return siguiente is null ? null : await TomarAsync(siguiente.Value, ct);
    }

    public async Task<ConversacionResumenDto?> TransferirAsync(int id, TransferirSolicitud solicitud, CancellationToken ct)
    {
        var conversacion = await db.Conversaciones.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (conversacion is null)
        {
            return null;
        }

        if (solicitud.AgenteId is { } agenteId
            && !await db.Usuarios.AnyAsync(u => u.Id == agenteId && u.Activo && u.EsAgente, ct))
        {
            throw new ReglaNegocioException("El agente no existe, está inactivo o no está marcado como agente.");
        }

        if (solicitud.EquipoId is { } equipoId && !await db.Equipos.AnyAsync(e => e.Id == equipoId && e.Activo, ct))
        {
            throw new ReglaNegocioException("El equipo no existe o está inactivo.");
        }

        conversacion.Transferir(solicitud.AgenteId, solicitud.EquipoId);
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Conversaciones, "Transferir conversación", nameof(Conversacion), id,
            $"Agente: {solicitud.AgenteId?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "-"}, equipo: {solicitud.EquipoId?.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "-"}");
        await GuardarAsync(ct);
        return await ObtenerAsync(id, ct);
    }

    public Task<ConversacionResumenDto?> DevolverAlBotAsync(int id, CancellationToken ct) =>
        CambiarEstadoAsync(id, c => c.DevolverAlBot(), "Devolver al bot", ct);

    public Task<ConversacionResumenDto?> CerrarAsync(int id, CancellationToken ct) =>
        CambiarEstadoAsync(id, c => c.Cerrar(UsuarioId, Ahora), "Cerrar conversación", ct);

    // ------------------------------------------------------------------ Mensajes del agente

    public async Task<MensajeDto?> ResponderAsync(int id, EnviarMensajeSolicitud solicitud, CancellationToken ct)
    {
        var conversacion = await db.Conversaciones.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (conversacion is null)
        {
            return null;
        }

        var texto = solicitud.Texto.Trim();
        if (texto.Length == 0)
        {
            throw new ReglaNegocioException("El mensaje está vacío.");
        }

        var usuarioId = UsuarioId;
        conversacion.ValidarRespuestaDeAgente(usuarioId, Ahora);
        var mensaje = await EnviarYRegistrarAsync(conversacion, texto, RemitenteTipo.Agente, usuarioId, ct);

        return new MensajeDto(mensaje.Id, mensaje.Direccion, mensaje.Remitente, actual.Nombre, mensaje.Tipo,
            mensaje.Contenido, mensaje.Estado, mensaje.ErrorDetalle, mensaje.CreadoEn);
    }

    public async Task CambiarDisponibilidadAsync(bool disponible, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstAsync(u => u.Id == UsuarioId, ct);
        if (disponible && !usuario.EsAgente)
        {
            throw new ReglaNegocioException("Tu usuario no está marcado como agente: pedile al administrador que lo active.");
        }

        usuario.Disponible = disponible;
        await db.SaveChangesAsync(ct);
    }

    // ------------------------------------------------------------------ Apoyo

    private async Task<ConversacionResumenDto?> CambiarEstadoAsync(int id, Action<Conversacion> cambio, string accion, CancellationToken ct)
    {
        var conversacion = await db.Conversaciones.FirstOrDefaultAsync(c => c.Id == id, ct);
        if (conversacion is null)
        {
            return null;
        }

        cambio(conversacion);
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Conversaciones, accion, nameof(Conversacion), id);
        await GuardarAsync(ct);
        return await ObtenerAsync(id, ct);
    }

    /// <summary>
    /// Envía por WhatsApp y guarda el mensaje. El resumen de la conversación se actualiza con ExecuteUpdate (sin control
    /// de concurrencia) para que un webhook que llegue al mismo tiempo nunca haga perder el registro de algo ya enviado.
    /// </summary>
    private async Task<Mensaje> EnviarYRegistrarAsync(Conversacion conversacion, string texto, RemitenteTipo remitente, int? agenteId, CancellationToken ct)
    {
        var canal = await db.CanalesMensajeria.AsNoTracking()
            .FirstOrDefaultAsync(c => c.ChatbotId == conversacion.ChatbotId && c.Activo, ct);
        if (canal?.PhoneNumberId is null || canal.AccessTokenCifrado is null)
        {
            throw new ReglaNegocioException("El chatbot de esta conversación no tiene un canal de WhatsApp configurado.");
        }

        var cliente = await db.Clientes.AsNoTracking()
            .Where(c => c.Id == conversacion.ClienteId)
            .Select(c => new { c.Telefono, c.IdentificadorWhatsApp })
            .FirstAsync(ct);

        var resultado = await whatsapp.EnviarTextoAsync(
            new CanalEnvio(canal.PhoneNumberId, protector.Descifrar(canal.AccessTokenCifrado), canal.ApiVersion),
            new DestinoWhatsApp(cliente.Telefono, cliente.IdentificadorWhatsApp),
            texto,
            ct);

        var ahora = Ahora;
        var mensaje = new Mensaje
        {
            ConversacionId = conversacion.Id,
            ExternalId = resultado.ExternalId,
            Direccion = DireccionMensaje.Saliente,
            Remitente = remitente,
            AgenteId = agenteId,
            Tipo = TipoMensaje.Texto,
            Contenido = texto,
            Estado = resultado.Exito ? EstadoEntrega.Enviado : EstadoEntrega.Fallido,
            ErrorDetalle = Normalizar.Recortar(resultado.Error, 500),
            EnviadoEn = resultado.Exito ? ahora : null,
        };
        db.Mensajes.Add(mensaje);
        await db.SaveChangesAsync(ct);

        var resumen = Normalizar.Recortar(texto, 200);
        await db.Conversaciones
            .Where(c => c.Id == conversacion.Id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.UltimoMensajeEn, (DateTime?)ahora)
                .SetProperty(c => c.UltimoMensajeResumen, resumen), ct);

        return mensaje;
    }

    private async Task GuardarAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ReglaNegocioException(
                "La conversación cambió mientras la editabas (otro agente la tomó o llegó un mensaje). Actualizá y volvé a intentarlo.");
        }
    }

    private IQueryable<ConversacionResumenDto> Proyectar(IQueryable<Conversacion> consulta)
    {
        var limiteVentana = Ahora.AddHours(-24);
        return consulta.Select(c => new ConversacionResumenDto(
            c.Id,
            c.ClienteId,
            db.Clientes.Where(x => x.Id == c.ClienteId).Select(x => x.Nombre).FirstOrDefault() ?? string.Empty,
            db.Clientes.Where(x => x.Id == c.ClienteId).Select(x => x.Telefono).FirstOrDefault(),
            c.Estado,
            c.EquipoId,
            db.Equipos.Where(x => x.Id == c.EquipoId).Select(x => x.Nombre).FirstOrDefault(),
            c.AgenteAsignadoId,
            db.Usuarios.Where(x => x.Id == c.AgenteAsignadoId).Select(x => x.Nombres + " " + x.Apellidos).FirstOrDefault(),
            c.IniciadaEn,
            c.UltimoMensajeEn,
            c.UltimoMensajeResumen,
            c.MensajesNoLeidos,
            c.UltimoMensajeClienteEn != null && c.UltimoMensajeClienteEn > limiteVentana,
            c.UltimoMensajeClienteEn == null ? null : c.UltimoMensajeClienteEn.Value.AddHours(24)));
    }
}
