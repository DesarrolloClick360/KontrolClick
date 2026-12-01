using KontrolBot.Domain.Entities.Comun;
using System.ComponentModel.DataAnnotations;

namespace KontrolBot.Domain.Entities.Seguridad;

/// <summary>Renovación del JWT. Se guarda el hash del token.</summary>
public class RefreshToken : IMarcaCreacion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    [Required, MaxLength(100)] public string TokenHash { get; set; } = string.Empty;
    public DateTime CreadoEn { get; set; }
    public DateTime ExpiraEn { get; set; }
    public DateTime? RevocadoEn { get; set; }
    [MaxLength(100)] public string? ReemplazadoPorHash { get; set; }
    [MaxLength(45)] public string? IpCreacion { get; set; }

    public Usuario? Usuario { get; set; }
}
