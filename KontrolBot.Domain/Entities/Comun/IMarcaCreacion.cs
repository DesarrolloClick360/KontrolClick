namespace KontrolBot.Domain.Entities.Comun;

/// <summary>Entidades cuya fecha de creación completa el interceptor de SaveChanges con TimeProvider (no con DateTime.UtcNow).</summary>
public interface IMarcaCreacion
{
    DateTime CreadoEn { get; set; }
}
