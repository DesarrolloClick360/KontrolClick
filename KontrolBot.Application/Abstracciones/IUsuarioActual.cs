namespace KontrolBot.Application.Abstracciones;

/// <summary>Usuario autenticado de la solicitud. Nulo/vacío en webhooks y procesos programados.</summary>
public interface IUsuarioActual
{
    int? UsuarioId { get; }

    string? Nombre { get; }

    string? DireccionIp { get; }

    /// <summary>Permisos efectivos del token. Sirve para impedir que alguien otorgue permisos que no tiene.</summary>
    IReadOnlySet<string> Permisos { get; }
}
