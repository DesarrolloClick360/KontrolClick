using System.Globalization;
using System.Security.Claims;
using KontrolBot.Application.Abstracciones;
using KontrolBot.Contracts.Seguridad;

namespace KontrolBot.Api.Seguridad;

/// <summary>Lee el usuario del JWT. Fuera de una solicitud (procesos, arranque) todo queda vacío.</summary>
public sealed class UsuarioActualHttp(IHttpContextAccessor accesor) : IUsuarioActual
{
    private ClaimsPrincipal? Usuario => accesor.HttpContext?.User;

    public int? UsuarioId =>
        int.TryParse(Usuario?.FindFirstValue(ClaimsKontrol.UsuarioId), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;

    public string? Nombre => Usuario?.FindFirstValue(ClaimsKontrol.Nombre);

    public string? DireccionIp => accesor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    private IReadOnlySet<string>? _permisos;

    /// <summary>Se arma una sola vez por solicitud (la clase es scoped): ValidarSinEscalada la consulta en bucle.</summary>
    public IReadOnlySet<string> Permisos => _permisos ??=
        Usuario?.FindAll(ClaimsKontrol.Permiso).Select(c => c.Value).ToHashSet(StringComparer.Ordinal)
        ?? new HashSet<string>(StringComparer.Ordinal);
}
