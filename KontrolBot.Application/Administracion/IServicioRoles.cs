using KontrolBot.Contracts.Administracion;

namespace KontrolBot.Application.Administracion;

public interface IServicioRoles
{
    Task<IReadOnlyList<RolDto>> ListarAsync(CancellationToken ct);

    Task<RolDto?> ObtenerAsync(int id, CancellationToken ct);

    /// <summary>Catálogo de permisos (módulo × acción) para armar la matriz en pantalla.</summary>
    Task<IReadOnlyList<PermisoDto>> CatalogoPermisosAsync(CancellationToken ct);

    Task<RolDto> CrearAsync(GuardarRolSolicitud solicitud, CancellationToken ct);

    Task<RolDto?> ActualizarAsync(int id, GuardarRolSolicitud solicitud, CancellationToken ct);

    /// <summary>Solo roles propios de la empresa y sin usuarios asignados.</summary>
    Task<bool> EliminarAsync(int id, CancellationToken ct);
}
