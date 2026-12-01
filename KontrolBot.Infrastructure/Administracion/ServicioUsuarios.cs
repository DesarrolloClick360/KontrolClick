using KontrolBot.Application.Abstracciones;
using KontrolBot.Application.Administracion;
using KontrolBot.Contracts.Administracion;
using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Plataforma;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Administracion;

internal sealed class ServicioUsuarios(
    EmpresaDbContext db,
    CatalogoDbContext catalogo,
    IContextoEmpresa contexto,
    IUsuarioActual actual,
    TimeProvider reloj) : IServicioUsuarios
{
    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    // ------------------------------------------------------------------ Consultas

    public async Task<IReadOnlyList<UsuarioDto>> ListarAsync(bool incluirInactivos, CancellationToken ct)
    {
        var consulta = db.Usuarios.AsNoTracking();
        if (!incluirInactivos)
        {
            consulta = consulta.Where(u => u.Activo);
        }

        return await Proyectar(consulta.OrderBy(u => u.Nombres).ThenBy(u => u.Apellidos)).ToListAsync(ct);
    }

    public Task<UsuarioDto?> ObtenerAsync(int id, CancellationToken ct) =>
        Proyectar(db.Usuarios.AsNoTracking().Where(u => u.Id == id)).FirstOrDefaultAsync(ct);

    public async Task<LicenciaUsoDto> ObtenerLicenciaAsync(CancellationToken ct) =>
        new(await db.Usuarios.CountAsync(u => u.Activo, ct), await MaxUsuariosAsync(ct));

    // ------------------------------------------------------------------ Alta y edición

    public async Task<UsuarioCreadoDto> CrearAsync(CrearUsuarioSolicitud solicitud, CancellationToken ct)
    {
        await ValidarCupoLicenciaAsync(ct);

        var correo = Normalizar.Correo(solicitud.Correo);
        if (await db.Usuarios.AnyAsync(u => u.Correo == correo, ct))
        {
            throw new ReglaNegocioException($"Ya existe un usuario con el correo {correo}.");
        }

        var roles = await RolesValidosAsync(solicitud.RolIds, ct);
        var password = GeneradorPasswordTemporal.Generar();
        var usuario = new Usuario
        {
            Nombres = solicitud.Nombres.Trim(),
            Apellidos = solicitud.Apellidos.Trim(),
            Correo = correo,
            Telefono = Limpio(solicitud.Telefono),
            EsAgente = solicitud.EsAgente,
            CapacidadMaxima = solicitud.CapacidadMaxima,
            PasswordHash = HasherPassword.Hashear(password),
            DebeCambiarPassword = true,
        };
        foreach (var rol in roles)
        {
            usuario.Roles.Add(new UsuarioRol { Usuario = usuario, Rol = rol });
        }

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync(ct);

        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Usuarios, "Crear usuario", nameof(Usuario), usuario.Id,
            $"{correo} con roles: {string.Join(", ", roles.Select(r => r.Nombre))}");
        await db.SaveChangesAsync(ct);

        return new UsuarioCreadoDto((await ObtenerAsync(usuario.Id, ct))!, password);
    }

    public async Task<UsuarioDto?> ActualizarAsync(int id, ActualizarUsuarioSolicitud solicitud, CancellationToken ct)
    {
        var usuario = await db.Usuarios.Include(u => u.Roles).ThenInclude(ur => ur.Rol).FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return null;
        }

        var roles = await RolesValidosAsync(solicitud.RolIds, ct);
        var idsNuevos = roles.Select(r => r.Id).ToHashSet();

        var eraAdministrador = usuario.Roles.Any(ur => ur.Rol!.Nombre == SembradorEmpresa.RolAdministrador);
        var seraAdministrador = roles.Any(r => r.Nombre == SembradorEmpresa.RolAdministrador);
        if (eraAdministrador && !seraAdministrador && usuario.Activo)
        {
            await ReglasAdministracion.ValidarQueQuedeAdministradorAsync(db, usuario.Id, ct);
        }

        usuario.Nombres = solicitud.Nombres.Trim();
        usuario.Apellidos = solicitud.Apellidos.Trim();
        usuario.Telefono = Limpio(solicitud.Telefono);
        usuario.EsAgente = solicitud.EsAgente;
        usuario.CapacidadMaxima = solicitud.CapacidadMaxima;
        if (!usuario.EsAgente)
        {
            usuario.Disponible = false;
        }

        foreach (var quitar in usuario.Roles.Where(ur => !idsNuevos.Contains(ur.RolId)).ToList())
        {
            usuario.Roles.Remove(quitar);
            db.UsuariosRoles.Remove(quitar);
        }

        var actuales = usuario.Roles.Select(ur => ur.RolId).ToHashSet();
        foreach (var rol in roles.Where(r => !actuales.Contains(r.Id)))
        {
            usuario.Roles.Add(new UsuarioRol { Usuario = usuario, Rol = rol });
        }

        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Usuarios, "Editar usuario", nameof(Usuario), usuario.Id,
            $"Roles: {string.Join(", ", roles.Select(r => r.Nombre))}");
        await db.SaveChangesAsync(ct);
        return await ObtenerAsync(id, ct);
    }

    // ------------------------------------------------------------------ Estado y acceso

    /// <summary>Libera el cupo de licencia y cierra sus sesiones al instante.</summary>
    public async Task<bool> DesactivarAsync(int id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return false;
        }

        if (id == actual.UsuarioId)
        {
            throw new ReglaNegocioException("No podés desactivar tu propio usuario.");
        }

        if (!usuario.Activo)
        {
            return true;
        }

        await ReglasAdministracion.ValidarQueQuedeAdministradorAsync(db, usuario.Id, ct);
        usuario.Activo = false;
        usuario.Disponible = false;
        await RevocarSesionesAsync(usuario.Id, ct);
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Usuarios, "Desactivar usuario", nameof(Usuario), usuario.Id, usuario.Correo);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ReactivarAsync(int id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return false;
        }

        if (usuario.Activo)
        {
            return true;
        }

        await ValidarCupoLicenciaAsync(ct);
        usuario.Activo = true;
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Usuarios, "Reactivar usuario", nameof(Usuario), usuario.Id, usuario.Correo);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<PasswordTemporalDto?> RestablecerPasswordAsync(int id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return null;
        }

        var password = GeneradorPasswordTemporal.Generar();
        usuario.PasswordHash = HasherPassword.Hashear(password);
        usuario.DebeCambiarPassword = true;
        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        await RevocarSesionesAsync(usuario.Id, ct);
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Usuarios, "Restablecer contraseña", nameof(Usuario), usuario.Id, usuario.Correo);
        await db.SaveChangesAsync(ct);
        return new PasswordTemporalDto(usuario.Correo, password);
    }

    public async Task<bool> DesbloquearAsync(int id, CancellationToken ct)
    {
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return false;
        }

        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Usuarios, "Desbloquear usuario", nameof(Usuario), usuario.Id, usuario.Correo);
        await db.SaveChangesAsync(ct);
        return true;
    }

    // ------------------------------------------------------------------ Permisos por usuario

    public async Task<PermisosUsuarioDto?> ObtenerPermisosAsync(int id, CancellationToken ct)
    {
        if (!await db.Usuarios.AnyAsync(u => u.Id == id, ct))
        {
            return null;
        }

        var deRoles = await db.UsuariosRoles
            .Where(ur => ur.UsuarioId == id && ur.Rol!.Activo)
            .SelectMany(ur => ur.Rol!.Permisos.Select(rp => rp.Permiso!.Codigo))
            .Distinct()
            .ToListAsync(ct);
        var excepciones = await db.UsuariosPermisos
            .Where(up => up.UsuarioId == id)
            .Select(up => new ExcepcionPermisoDto(up.Permiso!.Codigo, up.Concedido))
            .ToListAsync(ct);

        var efectivos = deRoles.ToHashSet(StringComparer.Ordinal);
        foreach (var excepcion in excepciones)
        {
            if (excepcion.Concedido)
            {
                efectivos.Add(excepcion.Codigo);
            }
            else
            {
                efectivos.Remove(excepcion.Codigo);
            }
        }

        return new PermisosUsuarioDto(
            [.. deRoles.Order(StringComparer.Ordinal)],
            [.. excepciones.OrderBy(e => e.Codigo, StringComparer.Ordinal)],
            [.. efectivos.Order(StringComparer.Ordinal)]);
    }

    /// <summary>Reemplaza todas las excepciones del usuario por las enviadas.</summary>
    public async Task<PermisosUsuarioDto?> GuardarExcepcionesAsync(int id, GuardarExcepcionesSolicitud solicitud, CancellationToken ct)
    {
        var usuario = await db.Usuarios.Include(u => u.Roles).ThenInclude(ur => ur.Rol).FirstOrDefaultAsync(u => u.Id == id, ct);
        if (usuario is null)
        {
            return null;
        }

        var codigos = solicitud.Excepciones.Select(e => e.Codigo).ToList();
        if (codigos.Count != codigos.Distinct(StringComparer.Ordinal).Count())
        {
            throw new ReglaNegocioException("Un permiso aparece repetido en las excepciones.");
        }

        var permisos = await db.Permisos.Where(p => codigos.Contains(p.Codigo)).ToDictionaryAsync(p => p.Codigo, StringComparer.Ordinal, ct);
        var desconocidos = codigos.Where(c => !permisos.ContainsKey(c)).ToList();
        if (desconocidos.Count > 0)
        {
            throw new ReglaNegocioException($"Permisos desconocidos: {string.Join(", ", desconocidos)}.");
        }

        ReglasAdministracion.ValidarSinEscalada(actual, solicitud.Excepciones.Where(e => e.Concedido).Select(e => e.Codigo));

        if (usuario.Roles.Any(ur => ur.Rol!.Nombre == SembradorEmpresa.RolAdministrador) && solicitud.Excepciones.Any(e => !e.Concedido))
        {
            throw new ReglaNegocioException("A un administrador no se le quitan permisos: quitale el rol Administrador primero.");
        }

        var actuales = await db.UsuariosPermisos.Where(up => up.UsuarioId == id).ToListAsync(ct);
        db.UsuariosPermisos.RemoveRange(actuales);
        foreach (var excepcion in solicitud.Excepciones)
        {
            db.UsuariosPermisos.Add(new UsuarioPermiso { UsuarioId = id, PermisoId = permisos[excepcion.Codigo].Id, Concedido = excepcion.Concedido });
        }

        ReglasAdministracion.Auditar(db, actual, reloj, ModuloSistema.Roles, "Excepciones de permisos", nameof(Usuario), id,
            string.Join(", ", solicitud.Excepciones.Select(e => (e.Concedido ? "+" : "-") + e.Codigo)));
        await db.SaveChangesAsync(ct);
        return await ObtenerPermisosAsync(id, ct);
    }

    // ------------------------------------------------------------------ Apoyo

    private IQueryable<UsuarioDto> Proyectar(IQueryable<Usuario> consulta)
    {
        var ahora = Ahora;
        return consulta.Select(u => new UsuarioDto(
            u.Id,
            u.Nombres,
            u.Apellidos,
            u.Nombres + " " + u.Apellidos,
            u.Correo,
            u.Telefono,
            u.Activo,
            u.EsAgente,
            u.Disponible,
            u.CapacidadMaxima,
            u.BloqueadoHasta != null && u.BloqueadoHasta > ahora,
            u.DebeCambiarPassword,
            u.UltimoAcceso,
            u.Roles.OrderBy(r => r.Rol!.Nombre).Select(r => new RolResumenDto(r.RolId, r.Rol!.Nombre)).ToList()));
    }

    private Task<int> MaxUsuariosAsync(CancellationToken ct) =>
        catalogo.Empresas.Where(e => e.Id == contexto.EmpresaId).Select(e => e.MaxUsuarios).FirstAsync(ct);

    private async Task ValidarCupoLicenciaAsync(CancellationToken ct)
    {
        var maximo = await MaxUsuariosAsync(ct);
        var activos = await db.Usuarios.CountAsync(u => u.Activo, ct);
        if (activos >= maximo)
        {
            throw new ReglaNegocioException(
                $"La licencia permite {maximo} usuarios activos y ya están en uso todos. Desactivá un usuario o pedí ampliar la licencia.");
        }
    }

    /// <summary>Roles activos y existentes; asignar uno exige tener todos sus permisos (sin escalada).</summary>
    private async Task<List<Rol>> RolesValidosAsync(IReadOnlyList<int> rolIds, CancellationToken ct)
    {
        var ids = rolIds.Distinct().ToList();
        var roles = await db.Roles
            .Include(r => r.Permisos).ThenInclude(rp => rp.Permiso)
            .Where(r => ids.Contains(r.Id) && r.Activo)
            .ToListAsync(ct);
        if (roles.Count != ids.Count)
        {
            throw new ReglaNegocioException("Uno o más roles no existen o están inactivos.");
        }

        ReglasAdministracion.ValidarSinEscalada(actual, roles.SelectMany(r => r.Permisos.Select(rp => rp.Permiso!.Codigo)));
        return roles;
    }

    private Task RevocarSesionesAsync(int usuarioId, CancellationToken ct)
    {
        var ahora = Ahora;
        return db.RefreshTokens
            .Where(t => t.UsuarioId == usuarioId && t.RevocadoEn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
    }

    private static string? Limpio(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}
