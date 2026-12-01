using KontrolBot.Api.Seguridad;
using KontrolBot.Application.Administracion;
using KontrolBot.Contracts.Administracion;
using KontrolBot.Contracts.Enums;
using Microsoft.AspNetCore.Mvc;

namespace KontrolBot.Api.Controllers;

[ApiController]
[Route("api/roles")]
public sealed class RolesController(IServicioRoles servicio) : ControllerBase
{
    [HttpGet]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Ver)]
    public async Task<ActionResult<IReadOnlyList<RolDto>>> Listar(CancellationToken ct) =>
        Ok(await servicio.ListarAsync(ct));

    [HttpGet("permisos")]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Ver)]
    public async Task<ActionResult<IReadOnlyList<PermisoDto>>> CatalogoPermisos(CancellationToken ct) =>
        Ok(await servicio.CatalogoPermisosAsync(ct));

    [HttpGet("{id:int}")]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Ver)]
    public async Task<ActionResult<RolDto>> Obtener(int id, CancellationToken ct) =>
        await servicio.ObtenerAsync(id, ct) is { } rol ? Ok(rol) : NotFound();

    [HttpPost]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Crear)]
    public async Task<ActionResult<RolDto>> Crear(GuardarRolSolicitud solicitud, CancellationToken ct)
    {
        var rol = await servicio.CrearAsync(solicitud, ct);
        return CreatedAtAction(nameof(Obtener), new { id = rol.Id }, rol);
    }

    [HttpPut("{id:int}")]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Editar)]
    public async Task<ActionResult<RolDto>> Actualizar(int id, GuardarRolSolicitud solicitud, CancellationToken ct) =>
        await servicio.ActualizarAsync(id, solicitud, ct) is { } rol ? Ok(rol) : NotFound();

    [HttpDelete("{id:int}")]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Eliminar)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken ct) =>
        await servicio.EliminarAsync(id, ct) ? NoContent() : NotFound();
}
