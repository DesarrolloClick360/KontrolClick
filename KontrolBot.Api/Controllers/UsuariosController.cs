using KontrolBot.Api.Seguridad;
using KontrolBot.Application.Administracion;
using KontrolBot.Contracts.Administracion;
using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Plataforma;
using Microsoft.AspNetCore.Mvc;

namespace KontrolBot.Api.Controllers;

/// <summary>Usuarios de la empresa en sesión. Cada acción exige su permiso y queda en la auditoría.</summary>
[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController(IServicioUsuarios servicio) : ControllerBase
{
    [HttpGet]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Ver)]
    public async Task<ActionResult<IReadOnlyList<UsuarioDto>>> Listar([FromQuery] bool incluirInactivos, CancellationToken ct) =>
        Ok(await servicio.ListarAsync(incluirInactivos, ct));

    [HttpGet("licencia")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Ver)]
    public async Task<ActionResult<LicenciaUsoDto>> Licencia(CancellationToken ct) =>
        Ok(await servicio.ObtenerLicenciaAsync(ct));

    [HttpGet("{id:int}")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Ver)]
    public async Task<ActionResult<UsuarioDto>> Obtener(int id, CancellationToken ct) =>
        await servicio.ObtenerAsync(id, ct) is { } usuario ? Ok(usuario) : NotFound();

    /// <summary>La respuesta trae la contraseña temporal: es la única vez que se muestra.</summary>
    [HttpPost]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Crear)]
    public async Task<ActionResult<UsuarioCreadoDto>> Crear(CrearUsuarioSolicitud solicitud, CancellationToken ct)
    {
        var creado = await servicio.CrearAsync(solicitud, ct);
        return CreatedAtAction(nameof(Obtener), new { id = creado.Usuario.Id }, creado);
    }

    [HttpPut("{id:int}")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Editar)]
    public async Task<ActionResult<UsuarioDto>> Actualizar(int id, ActualizarUsuarioSolicitud solicitud, CancellationToken ct) =>
        await servicio.ActualizarAsync(id, solicitud, ct) is { } usuario ? Ok(usuario) : NotFound();

    [HttpPost("{id:int}/desactivar")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Eliminar)]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct) =>
        await servicio.DesactivarAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/reactivar")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Editar)]
    public async Task<IActionResult> Reactivar(int id, CancellationToken ct) =>
        await servicio.ReactivarAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/restablecer-password")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Editar)]
    public async Task<ActionResult<PasswordTemporalDto>> RestablecerPassword(int id, CancellationToken ct) =>
        await servicio.RestablecerPasswordAsync(id, ct) is { } temporal ? Ok(temporal) : NotFound();

    [HttpPost("{id:int}/desbloquear")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Editar)]
    public async Task<IActionResult> Desbloquear(int id, CancellationToken ct) =>
        await servicio.DesbloquearAsync(id, ct) ? NoContent() : NotFound();

    [HttpGet("{id:int}/permisos")]
    [RequierePermiso(ModuloSistema.Usuarios, AccionPermiso.Ver)]
    public async Task<ActionResult<PermisosUsuarioDto>> Permisos(int id, CancellationToken ct) =>
        await servicio.ObtenerPermisosAsync(id, ct) is { } permisos ? Ok(permisos) : NotFound();

    /// <summary>Reemplaza las excepciones del usuario (conceder o quitar permisos puntuales).</summary>
    [HttpPut("{id:int}/permisos")]
    [RequierePermiso(ModuloSistema.Roles, AccionPermiso.Editar)]
    public async Task<ActionResult<PermisosUsuarioDto>> GuardarExcepciones(int id, GuardarExcepcionesSolicitud solicitud, CancellationToken ct) =>
        await servicio.GuardarExcepcionesAsync(id, solicitud, ct) is { } permisos ? Ok(permisos) : NotFound();
}
