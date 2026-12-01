using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa;

/// <summary>
/// Catálogo de permisos y roles base de cada empresa. Idempotente: corre en cada arranque.
/// Si se agrega un módulo al enum, sus permisos se crean solos y el Administrador los recibe.
/// Supervisor y Agente solo se crean la primera vez: después la empresa los ajusta a su gusto.
/// </summary>
internal static class SembradorEmpresa
{
    public const string RolAdministrador = "Administrador";
    public const string RolSupervisor = "Supervisor";
    public const string RolAgente = "Agente";

    public static async Task SembrarAsync(EmpresaDbContext db, CancellationToken ct)
    {
        var existentes = (await db.Permisos.Select(p => p.Codigo).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal);

        foreach (var modulo in Enum.GetValues<ModuloSistema>().Where(m => m != ModuloSistema.Empresas))
        {
            foreach (var accion in Enum.GetValues<AccionPermiso>())
            {
                var codigo = $"{modulo}.{accion}";
                if (existentes.Add(codigo))
                {
                    db.Permisos.Add(new Permiso { Modulo = modulo, Accion = accion, Codigo = codigo, Descripcion = $"{accion} en {modulo}" });
                }
            }
        }

        await db.SaveChangesAsync(ct);

        var permisos = await db.Permisos.ToListAsync(ct);
        await AsegurarRolAsync(db, RolAdministrador, "Administra la empresa: usuarios, roles y permisos.", permisos, sincronizar: true, ct);
        await AsegurarRolAsync(db, RolSupervisor, "Supervisa la atención y la cartera.", permisos.Where(EsDeSupervisor), sincronizar: false, ct);
        await AsegurarRolAsync(db, RolAgente, "Atiende conversaciones y tickets.", permisos.Where(EsDeAgente), sincronizar: false, ct);
        await db.SaveChangesAsync(ct);
    }

    private static async Task AsegurarRolAsync(
        EmpresaDbContext db, string nombre, string descripcion, IEnumerable<Permiso> permisos, bool sincronizar, CancellationToken ct)
    {
        var rol = await db.Roles.Include(r => r.Permisos).FirstOrDefaultAsync(r => r.Nombre == nombre, ct);
        if (rol is null)
        {
            rol = new Rol { Nombre = nombre, Descripcion = descripcion, EsSistema = true };
            db.Roles.Add(rol);
        }
        else if (!sincronizar)
        {
            return;
        }

        var asignados = rol.Permisos.Select(rp => rp.PermisoId).ToHashSet();
        foreach (var permiso in permisos.Where(p => !asignados.Contains(p.Id)))
        {
            rol.Permisos.Add(new RolPermiso { Rol = rol, PermisoId = permiso.Id });
        }
    }

    private static bool EsDeSupervisor(Permiso p) =>
        p.Modulo is not (ModuloSistema.Roles or ModuloSistema.Configuracion)
        && (p.Modulo != ModuloSistema.Usuarios || p.Accion == AccionPermiso.Ver);

    private static bool EsDeAgente(Permiso p) => p.Modulo switch
    {
        ModuloSistema.Dashboard or ModuloSistema.Cartera => p.Accion == AccionPermiso.Ver,
        ModuloSistema.Conversaciones or ModuloSistema.Clientes or ModuloSistema.Tickets =>
            p.Accion is AccionPermiso.Ver or AccionPermiso.Crear or AccionPermiso.Editar,
        _ => false,
    };
}
