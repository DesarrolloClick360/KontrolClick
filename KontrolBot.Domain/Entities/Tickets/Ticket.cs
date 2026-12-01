using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Tickets;

public class Ticket : EntidadBase
{
    [Required, MaxLength(200)] public string Asunto { get; set; } = string.Empty;
    [MaxLength(2000)] public string? Descripcion { get; set; }
    public int ClienteId { get; set; }
    public int? ConversacionId { get; set; }
    public int? EquipoId { get; set; }
    public int? AgenteId { get; set; }

    public EstadoTicket Estado { get; set; } = EstadoTicket.Nuevo;
    public PrioridadTicket Prioridad { get; set; } = PrioridadTicket.Media;

    public DateTime? AsignadoEn { get; set; }
    /// <summary>Base del KPI de tiempo de primera respuesta.</summary>
    public DateTime? PrimeraRespuestaEn { get; set; }
    public DateTime? CerradoEn { get; set; }
    [MaxLength(1000)] public string? Resolucion { get; set; }

    // Reporte de ventas originadas desde el chatbot
    public bool EsVenta { get; set; }
    public decimal? MontoVenta { get; set; }

    public ICollection<TicketSeguimiento> Seguimientos { get; set; } = [];
}

/// <summary>Bitácora de seguimiento del caso (regla de negocio 2).</summary>
public class TicketSeguimiento
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int? UsuarioId { get; set; }
    [Required, MaxLength(1000)] public string Comentario { get; set; } = string.Empty;
    public EstadoTicket? EstadoAnterior { get; set; }
    public EstadoTicket? EstadoNuevo { get; set; }
    public DateTime Fecha { get; set; }

    public Ticket? Ticket { get; set; }
}
