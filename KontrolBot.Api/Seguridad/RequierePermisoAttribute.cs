using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Seguridad;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace KontrolBot.Api.Seguridad;

/// <summary>
/// [RequierePermiso(ModuloSistema.Tickets, AccionPermiso.Editar)]: exige sesión de empresa y ese permiso en el token.
/// Denegado por defecto: sin el permiso exacto, 403.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequierePermisoAttribute(ModuloSistema modulo, AccionPermiso accion) : AuthorizeAttribute, IAuthorizationRequirementData
{
    public ModuloSistema Modulo { get; } = modulo;
    public AccionPermiso Accion { get; } = accion;

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new ClaimsAuthorizationRequirement(ClaimsKontrol.Tipo, [TiposSesion.Empresa]);
        yield return new ClaimsAuthorizationRequirement(ClaimsKontrol.Permiso, [$"{Modulo}.{Accion}"]);
    }
}
