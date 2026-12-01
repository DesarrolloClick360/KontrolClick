namespace KontrolBot.Domain.Entities.Comun;

/// <summary>Base de las entidades de negocio. Con base de datos por empresa no hace falta EmpresaId.</summary>
public abstract class EntidadBase : IMarcaCreacion
{
    public int Id { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime CreadoEn { get; set; }
    public DateTime? ActualizadoEn { get; set; }
    public int? CreadoPorId { get; set; }
    public int? ActualizadoPorId { get; set; }
}
