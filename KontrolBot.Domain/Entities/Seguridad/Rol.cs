using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Seguridad;

public class Rol : EntidadBase
{
    [Required, MaxLength(60)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(250)] public string? Descripcion { get; set; }
    /// <summary>Roles base (Administrador, Supervisor, Agente): no se pueden eliminar.</summary>
    public bool EsSistema { get; set; }

    public ICollection<RolPermiso> Permisos { get; set; } = [];
    public ICollection<UsuarioRol> Usuarios { get; set; } = [];
}
