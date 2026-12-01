using KontrolBot.Application.Abstracciones;
using KontrolBot.Application.Administracion;
using KontrolBot.Contracts.Administracion;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Administracion;

/// <summary>
/// Roles de la empresa. Administrador es intocable (siempre tiene todos los permisos).
/// Supervisor y Agente son base: se les ajustan permisos pero no se renombran ni se eliminan.
/// </summary>
internal sealed class ServicioRoles(EmpresaDbContext db, IUsuarioActual actual, TimeProvider reloj) : IServicioRoles
{
    public async Task<IReadOnlyList<RolDto>> ListarAsync(CancellationToken ct) =>
        await Proyectar(db.Roles.AsNoTracking().Where(r => r.Activo).OrderByDescending(r => r.EsSistema).ThenBy(r => r.Nombre))
            .ToListAsync(ct);

    public Task<RolDto?> ObtenerAsync(int id, CancellationToken ct) =>
        Proyectar(db.Roles.AsNoTracking().Where(r => r.Id == id && r.Activo)).FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<PermisoDto>> CatalogoPermisosAsync(CancellationToken ct)
    {
        var permisos = await db.Permisos.AsNoTracking().ToListAsync(ct);
        return
        [
            .. permisos
                .OrderBy(p => p.Modulo)
                .ThenBy(p => p.Accion)
                .Select(p => new PermisoDto(p.Codigo, p.Modulo, p.Accion, p.Descripcion)),
        ];
    }

    public async Task<RolDto> CrearAsync(GuardarRolSolicitud solicitud, CancellationToken ct)
    {
        var nombre = solicitud.Nombre.Trim();
        await ValidarNombreLibreAsync(nombre, idActual: null, ct);
        var permisos = await PermisosValidosAsync(solicitud.Permisos, ct);

        var rol = new Rol { Nombre = nombre, Descripcion = Limpio(solicitud.Descripcion), EsSistema = false };
        foreach (var permiso in permisos)
        {
            rol.Permisos.Add(new RolPermiso { Rol = rol, PermisoId = permiso.Id });
        }

        db.Roles.Add(rol);
        await db.SaveChangesAsync(ct);
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Roles, "Crear rol", nameof(Rol), rol.Id,
            $"{nombre}: {string.Join(", ", permisos.Select(p => p.Codigo))}");
        await db.SaveChangesAsync(ct);
        return (await ObtenerAsync(rol.Id, ct))!;
    }

    public async Task<RolDto?> ActualizarAsync(int id, GuardarRolSolicitud solicitud, CancellationToken ct)
    {
        var rol = await db.Roles.Include(r => r.Permisos).FirstOrDefaultAsync(r => r.Id == id && r.Activo, ct);
        if (rol is null)
        {
            return null;
        }

        if (rol.Nombre == SembradorEmpresa.RolAdministrador)
        {
            throw new ReglaNegocioException("El rol Administrador no se modifica: siempre tiene todos los permisos.");
        }

        var nombre = solicitud.Nombre.Trim();
        if (rol.EsSistema && nombre != rol.Nombre)
        {
            throw new ReglaNegocioException($"El rol base {rol.Nombre} no se puede renombrar.");
        }

        await ValidarNombreLibreAsync(nombre, rol.Id, ct);
        var permisos = await PermisosValidosAsync(solicitud.Permisos, ct);
        var idsNuevos = permisos.Select(p => p.Id).ToHashSet();

        rol.Nombre = nombre;
        rol.Descripcion = Limpio(solicitud.Descripcion);
        foreach (var quitar in rol.Permisos.Where(rp => !idsNuevos.Contains(rp.PermisoId)).ToList())
        {
            rol.Permisos.Remove(quitar);
            db.RolesPermisos.Remove(quitar);
        }

        var actuales = rol.Permisos.Select(rp => rp.PermisoId).ToHashSet();
        foreach (var permiso in permisos.Where(p => !actuales.Contains(p.Id)))
        {
            rol.Permisos.Add(new RolPermiso { Rol = rol, PermisoId = permiso.Id });
        }

        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Roles, "Editar rol", nameof(Rol), rol.Id,
            $"{nombre}: {string.Join(", ", permisos.Select(p => p.Codigo))}");
        await db.SaveChangesAsync(ct);
        return await ObtenerAsync(id, ct);
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken ct)
    {
        var rol = await db.Roles.Include(r => r.Permisos).FirstOrDefaultAsync(r => r.Id == id, ct);
        if (rol is null)
        {
            return false;
        }

        if (rol.EsSistema)
        {
            throw new ReglaNegocioException($"El rol base {rol.Nombre} no se puede eliminar.");
        }

        if (await db.UsuariosRoles.AnyAsync(ur => ur.RolId == id, ct))
        {
            throw new ReglaNegocioException($"El rol {rol.Nombre} tiene usuarios asignados: quitáselo primero.");
        }

        db.RolesPermisos.RemoveRange(rol.Permisos);
        db.Roles.Remove(rol);
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Roles, "Eliminar rol", nameof(Rol), id, rol.Nombre);
        await db.SaveChangesAsync(ct);
        return true;
    }

    // ------------------------------------------------------------------ Apoyo

    private static IQueryable<RolDto> Proyectar(IQueryable<Rol> consulta) =>
        consulta.Select(r => new RolDto(
            r.Id,
            r.Nombre,
            r.Descripcion,
            r.EsSistema,
            r.Usuarios.Count(ur => ur.Usuario!.Activo),
            r.Permisos.Select(rp => rp.Permiso!.Codigo).OrderBy(c => c).ToList()));

    private async Task ValidarNombreLibreAsync(string nombre, int? idActual, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ReglaNegocioException("El nombre del rol es obligatorio.");
        }

        // Comparación sin distinguir mayúsculas (ILIKE de PostgreSQL); se escapan los comodines % y _.
        var patron = nombre.Replace(@"\", @"\\", StringComparison.Ordinal)
            .Replace("%", @"\%", StringComparison.Ordinal)
            .Replace("_", @"\_", StringComparison.Ordinal);
        if (await db.Roles.AnyAsync(r => r.Id != idActual && EF.Functions.ILike(r.Nombre, patron), ct))
        {
            throw new ReglaNegocioException($"Ya existe un rol llamado {nombre}.");
        }
    }

    /// <summary>Permisos existentes y que quien guarda también tenga (sin escalada).</summary>
    private async Task<List<Permiso>> PermisosValidosAsync(IReadOnlyList<string> codigos, CancellationToken ct)
    {
        var distintos = codigos.Select(c => c.Trim()).Distinct(StringComparer.Ordinal).ToList();
        var permisos = await db.Permisos.Where(p => distintos.Contains(p.Codigo)).ToListAsync(ct);
        var desconocidos = distintos.Except(permisos.Select(p => p.Codigo), StringComparer.Ordinal).ToList();
        if (desconocidos.Count > 0)
        {
            throw new ReglaNegocioException($"Permisos desconocidos: {string.Join(", ", desconocidos)}.");
        }

        ReglasAdministracion.ValidarSinEscalada(actual, distintos);
        return permisos;
    }

    private static string? Limpio(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
