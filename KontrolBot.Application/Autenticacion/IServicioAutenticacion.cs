using KontrolBot.Application.Comun;
using KontrolBot.Contracts.Autenticacion;

namespace KontrolBot.Application.Autenticacion;

public interface IServicioAutenticacion
{
    Task<Resultado<RespuestaAutenticacion>> IniciarSesionEmpresaAsync(LoginEmpresaSolicitud solicitud, string? ip, CancellationToken ct);

    Task<Resultado<RespuestaAutenticacion>> IniciarSesionMasterAsync(LoginMasterSolicitud solicitud, string? ip, CancellationToken ct);

    /// <summary>Rota el refresh token: el usado queda revocado. Si llega uno ya revocado, se revocan todas las sesiones del usuario.</summary>
    Task<Resultado<RespuestaAutenticacion>> RenovarAsync(RenovarTokenSolicitud solicitud, string? ip, CancellationToken ct);

    Task CerrarSesionAsync(RenovarTokenSolicitud solicitud, CancellationToken ct);

    /// <summary>Para usuarios de empresa requiere la empresa ya establecida en el scope (middleware).</summary>
    Task<Resultado<bool>> CambiarPasswordAsync(int usuarioId, bool esMaster, CambiarPasswordSolicitud solicitud, CancellationToken ct);
}
