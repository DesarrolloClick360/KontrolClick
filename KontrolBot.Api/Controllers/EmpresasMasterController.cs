using KontrolBot.Application.Plataforma;
using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Plataforma;
using KontrolBot.Contracts.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KontrolBot.Api.Controllers;

/// <summary>Panel master: alta de empresas, licencias, estado y rescate de accesos. Solo usuarios master.</summary>
[ApiController]
[Route("api/master/empresas")]
[Authorize(Policy = Politicas.Master)]
public sealed class EmpresasMasterController(IServicioEmpresas servicio) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmpresaResumenDto>>> Listar(CancellationToken ct) =>
        Ok(await servicio.ListarAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmpresaDetalleDto>> Obtener(int id, CancellationToken ct)
    {
        var detalle = await servicio.ObtenerAsync(id, ct);
        return detalle is null ? NotFound() : Ok(detalle);
    }

    /// <summary>La respuesta trae la contraseña temporal del administrador: es la única vez que se muestra.</summary>
    [HttpPost]
    public async Task<ActionResult<CrearEmpresaRespuesta>> Crear(CrearEmpresaSolicitud solicitud, CancellationToken ct)
    {
        var respuesta = await servicio.CrearAsync(solicitud, ct);
        return CreatedAtAction(nameof(Obtener), new { id = respuesta.EmpresaId }, respuesta);
    }

    [HttpPut("{id:int}/licencia")]
    public async Task<IActionResult> ActualizarLicencia(int id, ActualizarLicenciaSolicitud solicitud, CancellationToken ct) =>
        await servicio.ActualizarLicenciaAsync(id, solicitud, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/suspender")]
    public async Task<IActionResult> Suspender(int id, CancellationToken ct) =>
        await servicio.CambiarEstadoAsync(id, EstadoEmpresa.Suspendida, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/reactivar")]
    public async Task<IActionResult> Reactivar(int id, CancellationToken ct) =>
        await servicio.CambiarEstadoAsync(id, EstadoEmpresa.Activa, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/usuarios/{usuarioId:int}/restablecer-password")]
    public async Task<ActionResult<PasswordTemporalDto>> RestablecerPassword(int id, int usuarioId, CancellationToken ct)
    {
        var resultado = await servicio.RestablecerPasswordAsync(id, usuarioId, ct);
        return resultado is null ? NotFound() : Ok(resultado);
    }
}
