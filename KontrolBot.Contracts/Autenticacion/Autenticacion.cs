using System.ComponentModel.DataAnnotations;

namespace KontrolBot.Contracts.Autenticacion;

public sealed record LoginEmpresaSolicitud(
    [Required, MaxLength(40)] string CodigoEmpresa,
    [Required, EmailAddress, MaxLength(150)] string Correo,
    [Required, MaxLength(200)] string Password);

public sealed record LoginMasterSolicitud(
    [Required, EmailAddress, MaxLength(150)] string Correo,
    [Required, MaxLength(200)] string Password);

/// <summary>CodigoEmpresa nulo = sesión del usuario master de la plataforma.</summary>
public sealed record RenovarTokenSolicitud(
    [MaxLength(40)] string? CodigoEmpresa,
    [Required, MaxLength(200)] string RefreshToken);

public sealed record CambiarPasswordSolicitud(
    [Required, MaxLength(200)] string PasswordActual,
    [Required, MinLength(10), MaxLength(200)] string PasswordNueva);

public sealed record UsuarioSesionDto(
    int Id,
    string NombreCompleto,
    string Correo,
    bool EsMaster,
    string? CodigoEmpresa,
    string? NombreEmpresa,
    bool DebeCambiarPassword,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permisos);

public sealed record RespuestaAutenticacion(
    string AccessToken,
    DateTime AccessTokenExpiraEn,
    string RefreshToken,
    DateTime RefreshTokenExpiraEn,
    UsuarioSesionDto Usuario);
