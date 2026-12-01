using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Plataforma;

/// <summary>
/// Vive en el CATALOGO. Administra la plataforma: crea empresas, maneja licencias y puede rescatar accesos.
/// No pertenece a ninguna empresa ni puede abrir sus datos de negocio.
/// </summary>
public class UsuarioMaster : EntidadBase, ICuentaAcceso
{
    [Required, MaxLength(100)] public string Nombres { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string Apellidos { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Correo { get; set; } = string.Empty;

    /// <summary>Hash BCrypt.</summary>
    [Required, MaxLength(100)] public string PasswordHash { get; set; } = string.Empty;
    public bool DebeCambiarPassword { get; set; }

    public int IntentosFallidos { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public DateTime? UltimoAcceso { get; set; }

    [NotMapped] public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

    public ICollection<RefreshTokenMaster> RefreshTokens { get; set; } = [];
}

/// <summary>Renovación del JWT del usuario master. Se guarda el hash del token.</summary>
public class RefreshTokenMaster : IMarcaCreacion
{
    public int Id { get; set; }
    public int UsuarioMasterId { get; set; }
    [Required, MaxLength(100)] public string TokenHash { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; }
    public DateTime ExpiraEn { get; set; }
    public DateTime? RevocadoEn { get; set; }
    [MaxLength(100)] public string? ReemplazadoPorHash { get; set; }
    [MaxLength(45)] public string? IpCreacion { get; set; }

    public UsuarioMaster? UsuarioMaster { get; set; }
}
