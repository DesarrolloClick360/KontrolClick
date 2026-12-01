using System.Globalization;
using System.Security.Claims;
using KontrolBot.Contracts.Seguridad;
using KontrolBot.Infrastructure.Multiempresa;

namespace KontrolBot.Api.Seguridad;

/// <summary>
/// Corre después de autenticar. Con un token de empresa:
/// 1) establece la empresa del token en el scope (si se suspendió o venció la licencia, corta en ese momento,
///    aunque el token siga vigente), y
/// 2) si el usuario tiene contraseña temporal, solo le deja cambiarla o cerrar sesión.
/// </summary>
public sealed class EstablecerEmpresaMiddleware(RequestDelegate siguiente)
{
    private static readonly PathString[] RutasConPasswordTemporal =
    [
        "/api/auth/cambiar-password",
        "/api/auth/cerrar-sesion",
    ];

    public async Task InvokeAsync(HttpContext contexto, ResolutorEmpresa resolutor)
    {
        var usuario = contexto.User;
        if (usuario.Identity?.IsAuthenticated != true)
        {
            await siguiente(contexto);
            return;
        }

        if (usuario.FindFirstValue(ClaimsKontrol.Tipo) == TiposSesion.Empresa)
        {
            var empresaValida =
                int.TryParse(usuario.FindFirstValue(ClaimsKontrol.EmpresaId), NumberStyles.None, CultureInfo.InvariantCulture, out var empresaId)
                && await resolutor.EstablecerPorIdAsync(empresaId, contexto.RequestAborted);
            if (!empresaValida)
            {
                await Results.Problem(
                    title: "Empresa no disponible",
                    detail: "La empresa está suspendida o su licencia venció. Contactá al administrador de la plataforma.",
                    statusCode: StatusCodes.Status403Forbidden).ExecuteAsync(contexto);
                return;
            }
        }

        if (usuario.HasClaim(ClaimsKontrol.DebeCambiarPassword, "true")
            && !RutasConPasswordTemporal.Any(r => contexto.Request.Path.StartsWithSegments(r, StringComparison.OrdinalIgnoreCase)))
        {
            await Results.Problem(
                title: "Cambio de contraseña requerido",
                detail: "Tenés una contraseña temporal. Cambiala para continuar.",
                statusCode: StatusCodes.Status403Forbidden).ExecuteAsync(contexto);
            return;
        }

        await siguiente(contexto);
    }
}
