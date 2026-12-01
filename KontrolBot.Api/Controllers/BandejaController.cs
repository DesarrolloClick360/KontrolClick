using KontrolBot.Api.Seguridad;
using KontrolBot.Application.Conversaciones;
using KontrolBot.Contracts.Conversaciones;
using KontrolBot.Contracts.Enums;
using Microsoft.AspNetCore.Mvc;

namespace KontrolBot.Api.Controllers;

/// <summary>Bandeja de conversaciones para los agentes de la empresa en sesión.</summary>
[ApiController]
[Route("api/bandeja")]
public sealed class BandejaController(IServicioBandeja servicio) : ControllerBase
{
    [HttpGet]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Ver)]
    public async Task<ActionResult<IReadOnlyList<ConversacionResumenDto>>> Listar([FromQuery] FiltroBandeja filtro, CancellationToken ct) =>
        Ok(await servicio.ListarAsync(filtro, ct));

    [HttpGet("{id:int}")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Ver)]
    public async Task<ActionResult<ConversacionResumenDto>> Obtener(int id, CancellationToken ct) =>
        await servicio.ObtenerAsync(id, ct) is { } conversacion ? Ok(conversacion) : NotFound();

    /// <summary>Del más viejo al más nuevo. Para cargar los anteriores, pasá antesDeId con el Id del primer mensaje que ya tenés.</summary>
    [HttpGet("{id:int}/mensajes")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Ver)]
    public async Task<ActionResult<IReadOnlyList<MensajeDto>>> Mensajes(int id, [FromQuery] long? antesDeId, [FromQuery] int cantidad = 50, CancellationToken ct = default) =>
        await servicio.MensajesAsync(id, antesDeId, cantidad, ct) is { } mensajes ? Ok(mensajes) : NotFound();

    [HttpPost("{id:int}/leida")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Ver)]
    public async Task<IActionResult> MarcarLeida(int id, CancellationToken ct) =>
        await servicio.MarcarLeidaAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/tomar")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Editar)]
    public async Task<ActionResult<ConversacionResumenDto>> Tomar(int id, CancellationToken ct) =>
        await servicio.TomarAsync(id, ct) is { } conversacion ? Ok(conversacion) : NotFound();

    /// <summary>La conversación en espera más antigua de tus equipos. 204 si no hay ninguna.</summary>
    [HttpPost("siguiente")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Editar)]
    public async Task<ActionResult<ConversacionResumenDto>> TomarSiguiente(CancellationToken ct) =>
        await servicio.TomarSiguienteAsync(ct) is { } conversacion ? Ok(conversacion) : NoContent();

    [HttpPost("{id:int}/mensajes")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Editar)]
    public async Task<ActionResult<MensajeDto>> Responder(int id, EnviarMensajeSolicitud solicitud, CancellationToken ct) =>
        await servicio.ResponderAsync(id, solicitud, ct) is { } mensaje ? Ok(mensaje) : NotFound();

    [HttpPost("{id:int}/transferir")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Editar)]
    public async Task<ActionResult<ConversacionResumenDto>> Transferir(int id, TransferirSolicitud solicitud, CancellationToken ct) =>
        await servicio.TransferirAsync(id, solicitud, ct) is { } conversacion ? Ok(conversacion) : NotFound();

    [HttpPost("{id:int}/devolver-al-bot")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Editar)]
    public async Task<ActionResult<ConversacionResumenDto>> DevolverAlBot(int id, CancellationToken ct) =>
        await servicio.DevolverAlBotAsync(id, ct) is { } conversacion ? Ok(conversacion) : NotFound();

    [HttpPost("{id:int}/cerrar")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Editar)]
    public async Task<ActionResult<ConversacionResumenDto>> Cerrar(int id, CancellationToken ct) =>
        await servicio.CerrarAsync(id, ct) is { } conversacion ? Ok(conversacion) : NotFound();

    [HttpPut("disponibilidad")]
    [RequierePermiso(ModuloSistema.Conversaciones, AccionPermiso.Ver)]
    public async Task<IActionResult> Disponibilidad(DisponibilidadSolicitud solicitud, CancellationToken ct)
    {
        await servicio.CambiarDisponibilidadAsync(solicitud.Disponible, ct);
        return NoContent();
    }
}
