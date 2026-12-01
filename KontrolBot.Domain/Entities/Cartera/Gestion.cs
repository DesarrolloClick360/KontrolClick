using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Cartera;

/// <summary>
/// Compromiso del cliente de pagar en una fecha (lo registra el gestor o el bot).
/// Mientras esté vigente se pausan los recordatorios automáticos del documento (o de todo el cliente si DocumentoCobroId es nulo).
/// </summary>
public class PromesaPago : EntidadBase
{
    public int ClienteId { get; set; }
    /// <summary>Nulo = promesa sobre el saldo general del cliente.</summary>
    public int? DocumentoCobroId { get; set; }
    public int? ConversacionId { get; set; }

    public DateOnly FechaCompromiso { get; set; }
    [Required, MaxLength(3)] public string Moneda { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    [MaxLength(500)] public string? Comentario { get; set; }

    public EstadoPromesaPago Estado { get; private set; } = EstadoPromesaPago.Vigente;
    public DateTime? CerradaEn { get; private set; }

    public DocumentoCobro? DocumentoCobro { get; set; }

    /// <summary>Vigente pero con la fecha ya pasada: el proceso diario la marca como incumplida y reactiva los recordatorios.</summary>
    public bool VencioSinCumplir(DateOnly hoy) => Estado == EstadoPromesaPago.Vigente && hoy > FechaCompromiso;

    public void Cerrar(EstadoPromesaPago resultado, DateTime ahoraUtc)
    {
        if (Estado != EstadoPromesaPago.Vigente)
        {
            throw new ReglaNegocioException($"La promesa ya está cerrada ({Estado}).");
        }

        if (resultado == EstadoPromesaPago.Vigente)
        {
            throw new ReglaNegocioException("Una promesa se cierra como cumplida, incumplida o cancelada.");
        }

        Estado = resultado;
        CerradaEn = ahoraUtc;
    }
}

/// <summary>Bitácora de gestión de cobro (llamadas, mensajes, visitas). Solo se inserta, como la auditoría.</summary>
public class GestionCobro : IMarcaCreacion
{
    public long Id { get; set; }
    public int ClienteId { get; set; }
    public int? DocumentoCobroId { get; set; }
    public int? ConversacionId { get; set; }
    public int? PromesaPagoId { get; set; }
    /// <summary>Nulo = la registró el bot o un proceso automático.</summary>
    public int? UsuarioId { get; set; }

    public CanalGestion Canal { get; set; }
    public ResultadoGestion Resultado { get; set; }
    [MaxLength(1000)] public string? Comentario { get; set; }
    public DateTime CreadoEn { get; set; }
}

/// <summary>
/// Secuencia de recordatorios automáticos (ej.: 3 días antes, el día del vencimiento, 7 y 15 días después).
/// Un proceso diario la recorre dentro del horario del chatbot y agrupa por cliente: un solo mensaje
/// aunque tenga varios documentos en el mismo paso.
/// </summary>
public class PoliticaRecordatorio : EntidadBase
{
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    public int ChatbotId { get; set; }
    /// <summary>La que se usa para clientes sin política asignada. Solo una por chatbot.</summary>
    public bool PorDefecto { get; set; }

    public ICollection<PasoRecordatorio> Pasos { get; set; } = [];
}

public class PasoRecordatorio : EntidadBase
{
    public int PoliticaRecordatorioId { get; set; }
    /// <summary>Mismo criterio que DocumentoCobro.DiasRespectoVencimiento: -3 = tres días antes, 0 = el día, 7 = siete días después.</summary>
    public int DiasRespectoVencimiento { get; set; }
    /// <summary>Plantilla aprobada por Meta (fuera de la ventana de 24 h solo se puede escribir con plantilla).</summary>
    public int PlantillaId { get; set; }

    public PoliticaRecordatorio? Politica { get; set; }
}

/// <summary>
/// Registro de cada recordatorio enviado. Índice único (DocumentoCobroId, PasoRecordatorioId):
/// si el proceso corre dos veces el mismo día, no se reenvía.
/// </summary>
public class RecordatorioEnviado : IMarcaCreacion
{
    public long Id { get; set; }
    public int DocumentoCobroId { get; set; }
    public int PasoRecordatorioId { get; set; }
    public long? MensajeId { get; set; }
    public EstadoEntrega Estado { get; set; } = EstadoEntrega.Pendiente;
    [MaxLength(500)] public string? ErrorDetalle { get; set; }
    public DateTime CreadoEn { get; set; }
}
