using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Organizacion;

/// <summary>Equipo de atención (ej. Contabilidad, Asesoría legal). Reemplaza a Team de KontrolOne.</summary>
public class Equipo : EntidadBase
{
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(250)] public string? Descripcion { get; set; }
    public int? ResponsableId { get; set; }

    public ICollection<UsuarioEquipo> Miembros { get; set; } = [];
}

/// <summary>Un agente puede pertenecer a varios equipos.</summary>
public class UsuarioEquipo
{
    public int UsuarioId { get; set; }
    public int EquipoId { get; set; }
    public Equipo? Equipo { get; set; }
}
