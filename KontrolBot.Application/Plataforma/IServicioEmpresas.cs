using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Plataforma;

namespace KontrolBot.Application.Plataforma;

/// <summary>Operaciones del panel master sobre las empresas (tenants).</summary>
public interface IServicioEmpresas
{
    Task<IReadOnlyList<EmpresaResumenDto>> ListarAsync(CancellationToken ct);

    Task<EmpresaDetalleDto?> ObtenerAsync(int empresaId, CancellationToken ct);

    /// <summary>Registra la empresa, crea y migra su base, siembra permisos y roles y crea su administrador.</summary>
    Task<CrearEmpresaRespuesta> CrearAsync(CrearEmpresaSolicitud solicitud, CancellationToken ct);

    Task<bool> ActualizarLicenciaAsync(int empresaId, ActualizarLicenciaSolicitud solicitud, CancellationToken ct);

    Task<bool> CambiarEstadoAsync(int empresaId, EstadoEmpresa estado, CancellationToken ct);

    /// <summary>Rescate: nueva contraseña temporal, desbloquea la cuenta y cierra sus sesiones.</summary>
    Task<PasswordTemporalDto?> RestablecerPasswordAsync(int empresaId, int usuarioId, CancellationToken ct);
}
