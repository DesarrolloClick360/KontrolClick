using KontrolBot.Application.Abstracciones;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Auditoria;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Administracion;

/// <summary>Reglas compartidas por usuarios y roles.</summary>
internal static class ReglasAdministracion
{
    /// <summary>
    /// Nadie puede otorgar un permiso que él mismo no tiene (ni por rol ni por excepción).
    /// Evita que un usuario con "Usuarios.Crear" se fabrique un administrador.
    /// </summary>
    public static void ValidarSinEscalada(IUsuarioActual actual, IEnumerable<string> codigos)
    {
        var faltantes = codigos.Where(c => !actual.Permisos.Contains(c)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
        if (faltantes.Count > 0)
        {
            throw new ReglaNegocioException($"No podés otorgar permisos que no tenés: {string.Join(", ", faltantes)}.");
        }
    }

    /// <summary>La empresa nunca puede quedarse sin un administrador activo (quedaría sin quien gestione accesos).</summary>
    public static async Task ValidarQueQuedeAdministradorAsync(EmpresaDbContext db, int usuarioSaliente, CancellationToken ct)
    {
        var otros = await db.UsuariosRoles.CountAsync(
            ur => ur.UsuarioId != usuarioSaliente
                && ur.Usuario!.Activo
                && ur.Rol!.Activo
                && ur.Rol!.Nombre == SembradorEmpresa.RolAdministrador,
            ct);
        if (otros == 0)
        {
            throw new ReglaNegocioException("La empresa debe conservar al menos un administrador activo.");
        }
    }

    public static void Auditar(
        EmpresaDbContext db, IUsuarioActual actual, TimeProvider reloj, ModuloSistema modulo, string accion,
        string entidad, int entidadId, string? observaciones = null) =>
        db.RegistrosAuditoria.Add(new RegistroAuditoria
        {
            UsuarioId = actual.UsuarioId,
            UsuarioNombre = Normalizar.Recortar(actual.Nombre, 150),
            FechaHoraUtc = reloj.GetUtcNow().UtcDateTime,
            Modulo = modulo,
            Accion = accion,
            Entidad = entidad,
            EntidadId = entidadId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            Resultado = ResultadoAuditoria.Exitoso,
            Observaciones = Normalizar.Recortar(observaciones, 1000),
            DireccionIp = Normalizar.Recortar(actual.DireccionIp, 45),
        });
}
