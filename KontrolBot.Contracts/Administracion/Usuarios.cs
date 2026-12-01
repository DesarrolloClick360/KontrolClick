using System.ComponentModel.DataAnnotations;

namespace KontrolBot.Contracts.Administracion;

public sealed record RolResumenDto(int Id, string Nombre);

public sealed record UsuarioDto(
    int Id,
    string Nombres,
    string Apellidos,
    string NombreCompleto,
    string Correo,
    string? Telefono,
    bool Activo,
    bool EsAgente,
    bool Disponible,
    int CapacidadMaxima,
    bool Bloqueado,
    bool DebeCambiarPassword,
    DateTime? UltimoAcceso,
    IReadOnlyList<RolResumenDto> Roles);

public sealed record CrearUsuarioSolicitud(
    [Required, MaxLength(100)] string Nombres,
    [Required, MaxLength(100)] string Apellidos,
    [Required, EmailAddress, MaxLength(150)] string Correo,
    [MaxLength(20)] string? Telefono,
    bool EsAgente,
    [Range(1, 50)] int CapacidadMaxima,
    [Required, MinLength(1)] IReadOnlyList<int> RolIds);

/// <summary>El correo no se cambia: es la identidad de acceso. Para otro correo se crea otro usuario.</summary>
public sealed record ActualizarUsuarioSolicitud(
    [Required, MaxLength(100)] string Nombres,
    [Required, MaxLength(100)] string Apellidos,
    [MaxLength(20)] string? Telefono,
    bool EsAgente,
    [Range(1, 50)] int CapacidadMaxima,
    [Required, MinLength(1)] IReadOnlyList<int> RolIds);

/// <summary>La contraseña temporal se muestra UNA sola vez.</summary>
public sealed record UsuarioCreadoDto(UsuarioDto Usuario, string PasswordTemporal);

/// <summary>Uso de la licencia: usuarios activos contra el máximo contratado.</summary>
public sealed record LicenciaUsoDto(int UsuariosActivos, int MaxUsuarios)
{
    public int Disponibles => Math.Max(0, MaxUsuarios - UsuariosActivos);
}

public sealed record ExcepcionPermisoDto([Required, MaxLength(60)] string Codigo, bool Concedido);

public sealed record GuardarExcepcionesSolicitud([Required] IReadOnlyList<ExcepcionPermisoDto> Excepciones);

/// <summary>De dónde sale cada permiso: lo que dan sus roles, las excepciones del usuario y el resultado final.</summary>
public sealed record PermisosUsuarioDto(
    IReadOnlyList<string> DeRoles,
    IReadOnlyList<ExcepcionPermisoDto> Excepciones,
    IReadOnlyList<string> Efectivos);
