using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Contracts.Plataforma;

public sealed record EmpresaResumenDto(
    int Id,
    string Codigo,
    string RazonSocial,
    string? NombreComercial,
    string Pais,
    string Moneda,
    PlanSuscripcion Plan,
    EstadoEmpresa Estado,
    DateTime FechaInicio,
    DateTime? FechaVencimiento,
    int MaxUsuarios,
    int MaxChatbots);

public sealed record UsuarioEmpresaDto(
    int Id,
    string NombreCompleto,
    string Correo,
    bool Activo,
    bool EsAgente,
    bool Bloqueado,
    DateTime? UltimoAcceso,
    IReadOnlyList<string> Roles);

/// <summary>Detalle para el panel master: licencia contratada contra uso real.</summary>
public sealed record EmpresaDetalleDto(
    EmpresaResumenDto Empresa,
    int UsuariosActivos,
    IReadOnlyList<UsuarioEmpresaDto> Usuarios);

public sealed record CrearEmpresaSolicitud(
    [Required, RegularExpression("^[a-z0-9_]{3,40}$", ErrorMessage = "Solo minúsculas, números y guion bajo (3 a 40).")] string Codigo,
    [Required, MaxLength(200)] string RazonSocial,
    [MaxLength(200)] string? NombreComercial,
    [MaxLength(20)] string? Nit,
    [Required, StringLength(2, MinimumLength = 2)] string Pais,
    [Required, StringLength(3, MinimumLength = 3)] string Moneda,
    [Required, MaxLength(60)] string ZonaHoraria,
    PlanSuscripcion Plan,
    [Range(1, 500)] int MaxUsuarios,
    [Range(1, 50)] int MaxChatbots,
    DateTime? FechaVencimiento,
    [Required, MaxLength(100)] string AdminNombres,
    [Required, MaxLength(100)] string AdminApellidos,
    [Required, EmailAddress, MaxLength(150)] string AdminCorreo);

/// <summary>La contraseña temporal se muestra UNA sola vez: no se guarda en claro en ningún lado.</summary>
public sealed record CrearEmpresaRespuesta(int EmpresaId, string Codigo, string AdminCorreo, string PasswordTemporal);

public sealed record ActualizarLicenciaSolicitud(
    PlanSuscripcion Plan,
    [Range(1, 500)] int MaxUsuarios,
    [Range(1, 50)] int MaxChatbots,
    DateTime? FechaVencimiento);

public sealed record PasswordTemporalDto(string Correo, string PasswordTemporal);
