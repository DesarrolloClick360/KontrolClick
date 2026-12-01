using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Metricas;

/// <summary>
/// Foto diaria de KPIs (reemplaza a WhatsAppStats). Cada dimensión nula = total general.
/// Índice único recomendado: (Fecha, ChatbotId, EquipoId, AgenteId). Se llena con un proceso nocturno.
/// </summary>
public class EstadisticaDiaria
{
    public int Id { get; set; }
    public DateOnly Fecha { get; set; }
    public int? ChatbotId { get; set; }
    public int? EquipoId { get; set; }
    public int? AgenteId { get; set; }

    public int ConversacionesIniciadas { get; set; }
    public int ResueltasPorBot { get; set; }
    public int EscaladasAAgente { get; set; }
    public int ConversacionesCerradas { get; set; }
    public int MensajesEntrantes { get; set; }
    public int MensajesSalientes { get; set; }
    public int TicketsCreados { get; set; }
    public int TicketsCerrados { get; set; }
    public TimeSpan? TiempoPrimeraRespuestaPromedio { get; set; }
    public TimeSpan? TiempoResolucionPromedio { get; set; }
    public int VentasCerradas { get; set; }
    public decimal MontoVentas { get; set; }
}

/// <summary>Meta simplificada (reemplaza a Goal de KontrolOne): se compara contra EstadisticaDiaria en el dashboard.</summary>
public class Meta : EntidadBase
{
    public AlcanceMeta Alcance { get; set; } = AlcanceMeta.Empresa;
    public int? EquipoId { get; set; }
    public int? AgenteId { get; set; }
    public TipoMetrica Metrica { get; set; }
    /// <summary>Siempre el día 1 del mes.</summary>
    public DateOnly Periodo { get; set; }
    public decimal Valor { get; set; }
}
