using System.Globalization;
using System.Security.Claims;
using KontrolBot.Api.Seguridad;
using KontrolBot.Application.Autenticacion;
using KontrolBot.Application.Comun;
using KontrolBot.Contracts.Autenticacion;
using KontrolBot.Contracts.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace KontrolBot.Api.Controllers;

/// <summary>Sesión de usuarios de empresa y del master (renovar, cerrar y cambiar contraseña sirven para ambos).</summary>
[ApiController]
[Route("api/auth")]
public sealed class AutenticacionController(IServicioAutenticacion servicio) : ControllerBase
{
    private string? Ip => HttpContext.Connection.RemoteIpAddress?.ToString();

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(PoliticasLimite.Acceso)]
    public async Task<ActionResult<RespuestaAutenticacion>> IniciarSesion(LoginEmpresaSolicitud solicitud, CancellationToken ct) =>
        Responder(await servicio.IniciarSesionEmpresaAsync(solicitud, Ip, ct));

    [HttpPost("master/login")]
    [AllowAnonymous]
    [EnableRateLimiting(PoliticasLimite.Acceso)]
    public async Task<ActionResult<RespuestaAutenticacion>> IniciarSesionMaster(LoginMasterSolicitud solicitud, CancellationToken ct) =>
        Responder(await servicio.IniciarSesionMasterAsync(solicitud, Ip, ct));

    [HttpPost("renovar")]
    [AllowAnonymous]
    [EnableRateLimiting(PoliticasLimite.Acceso)]
    public async Task<ActionResult<RespuestaAutenticacion>> Renovar(RenovarTokenSolicitud solicitud, CancellationToken ct) =>
        Responder(await servicio.RenovarAsync(solicitud, Ip, ct));

    [HttpPost("cerrar-sesion")]
    [AllowAnonymous]
    public async Task<IActionResult> CerrarSesion(RenovarTokenSolicitud solicitud, CancellationToken ct)
    {
        await servicio.CerrarSesionAsync(solicitud, ct);
        return NoContent();
    }

    /// <summary>Cierra las demás sesiones: después hay que volver a iniciar sesión.</summary>
    [HttpPost("cambiar-password")]
    [Authorize]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordSolicitud solicitud, CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimsKontrol.UsuarioId), NumberStyles.None, CultureInfo.InvariantCulture, out var usuarioId))
        {
            return Unauthorized();
        }

        var esMaster = User.FindFirstValue(ClaimsKontrol.Tipo) == TiposSesion.Master;
        var resultado = await servicio.CambiarPasswordAsync(usuarioId, esMaster, solicitud, ct);
        return resultado.Exito
            ? NoContent()
            : Problem(title: "No se pudo cambiar la contraseña", detail: resultado.Error, statusCode: StatusCodes.Status400BadRequest);
    }

    private ActionResult<RespuestaAutenticacion> Responder(Resultado<RespuestaAutenticacion> resultado) =>
        resultado.Exito
            ? Ok(resultado.Valor)
            : Problem(title: "No autorizado", detail: resultado.Error, statusCode: StatusCodes.Status401Unauthorized);
}
