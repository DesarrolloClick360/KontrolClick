using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Campanas;

/// <summary>Plantilla aprobada por el proveedor (WhatsApp exige plantilla para escribir primero al cliente).</summary>
public class PlantillaMensaje : EntidadBase
{
    public int ChatbotId { get; set; }
    [Required, MaxLength(100)] public string NombrePlantilla { get; set; } = string.Empty;
    [MaxLength(10)] public string Idioma { get; set; } = "es";
    public CategoriaPlantilla Categoria { get; set; } = CategoriaPlantilla.Utilidad;
    [MaxLength(60)] public string? Encabezado { get; set; }
    /// <summary>Cuerpo con variables {{1}}, {{2}}.</summary>
    [Required, MaxLength(1024)] public string Cuerpo { get; set; } = string.Empty;
    [MaxLength(60)] public string? Pie { get; set; }
    public EstadoPlantilla Estado { get; set; } = EstadoPlantilla.Borrador;
    [MaxLength(100)] public string? ExternalId { get; set; }
    [MaxLength(300)] public string? MotivoRechazo { get; set; }

}

/// <summary>Reemplaza a WhatsAppBroadcast.</summary>
public class Campana : EntidadBase
{
    [Required, MaxLength(150)] public string Nombre { get; set; } = string.Empty;
    public TipoCampana Tipo { get; set; }
    public int ChatbotId { get; set; }
    public int PlantillaId { get; set; }
    public EstadoCampana Estado { get; set; } = EstadoCampana.Borrador;
    public DateTime? ProgramadaPara { get; set; }
    public DateTime? IniciadaEn { get; set; }
    public DateTime? CompletadaEn { get; set; }

    // Contadores para el reporte
    public int TotalDestinatarios { get; set; }
    public int Enviados { get; set; }
    public int Entregados { get; set; }
    public int Leidos { get; set; }
    public int Fallidos { get; set; }

    public PlantillaMensaje? Plantilla { get; set; }
    public ICollection<CampanaDestinatario> Destinatarios { get; set; } = [];
}

/// <summary>Apunta al CLIENTE (no a la conversación): el primer envío puede crear la conversación.</summary>
public class CampanaDestinatario
{
    public int Id { get; set; }
    public int CampanaId { get; set; }
    public int ClienteId { get; set; }
    public EstadoEntrega Estado { get; set; } = EstadoEntrega.Pendiente;
    /// <summary>Valores de las variables de la plantilla para este cliente (monto, fecha de vencimiento…).</summary>
    public string? VariablesJson { get; set; }
    public long? MensajeId { get; set; }
    [MaxLength(500)] public string? ErrorDetalle { get; set; }
    public DateTime? EnviadoEn { get; set; }
    public DateTime? EntregadoEn { get; set; }
    public DateTime? LeidoEn { get; set; }

    public Campana? Campana { get; set; }
}
