using KontrolBot.Contracts.Administracion;
using KontrolBot.Contracts.Plataforma;

namespace KontrolBot.Application.Administracion;

/// <summary>
/// Usuarios de la empresa en sesión. Los cambios de roles y permisos aplican cuando el usuario renueva su token
/// (como máximo en los minutos de vigencia del access token).
/// </summary>
public interface IServicioUsuarios
{
    Task<IReadOnlyList<UsuarioDto>> ListarAsync(bool incluirInactivos, CancellationToken ct);

    Task<UsuarioDto?> ObtenerAsync(int id, CancellationToken ct);

    Task<LicenciaUsoDto> ObtenerLicenciaAsync(CancellationToken ct);

    Task<UsuarioCreadoDto> CrearAsync(CrearUsuarioSolicitud solicitud, CancellationToken ct);

    Task<UsuarioDto?> ActualizarAsync(int id, ActualizarUsuarioSolicitud solicitud, CancellationToken ct);

    Task<bool> DesactivarAsync(int id, CancellationToken ct);

    Task<bool> ReactivarAsync(int id, CancellationToken ct);

    Task<PasswordTemporalDto?> RestablecerPasswordAsync(int id, CancellationToken ct);

    Task<bool> DesbloquearAsync(int id, CancellationToken ct);

    Task<PermisosUsuarioDto?> ObtenerPermisosAsync(int id, CancellationToken ct);

    Task<PermisosUsuarioDto?> GuardarExcepcionesAsync(int id, GuardarExcepcionesSolicitud solicitud, CancellationToken ct);
}
