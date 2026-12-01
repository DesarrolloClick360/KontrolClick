using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Seguridad;

public class Usuario : EntidadBase, ICuentaAcceso
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Apellidos { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Correo { get; set; } = string.Empty;
    [MaxLength(20)] public string? Telefono { get; set; }
    [MaxLength(500)] public string? FotoUrl { get; set; }

    /// <summary>Hash BCrypt. Nunca la contraseña en claro.</summary>
    [Required, MaxLength(100)] public string PasswordHash { get; set; } = string.Empty;
    public bool DebeCambiarPassword { get; set; }

    // Protección contra fuerza bruta
    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public DateTime? UltimoAcceso { get; set; }

    // Recuperación de clave: se guarda el HASH del token, no el token
    [MaxLength(100)] public string? TokenRecuperacionHash { get; set; }
    public DateTime? TokenRecuperacionExpira { get; set; }

    // Atención al cliente (asignación automática de conversaciones)
    public bool EsAgente { get; set; }
    public bool Disponible { get; set; }
    public int CapacidadMaxima { get; set; } = 5;

    [NotMapped] public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

    public ICollection<UsuarioRol> Roles { get; set; } = [];
    public ICollection<UsuarioPermiso> PermisosPersonalizados { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
