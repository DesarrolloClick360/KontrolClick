using KontrolBot.Domain.Entities.Comun;
using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Conversaciones;

/// <summary>Tabla de alto volumen: Id long. Índices: (ConversacionId, CreadoEn) y ExternalId.</summary>
public class Mensaje : IMarcaCreacion
{
    public long Id { get; set; }
    public int ConversacionId { get; set; }
    /// <summary>Id del mensaje en el proveedor (wamid en Meta). Para estados de entrega y evitar duplicados del webhook.</summary>
    [MaxLength(150)] public string? ExternalId { get; set; }

    public DireccionMensaje Direccion { get; set; }
    public RemitenteTipo Remitente { get; set; }
    public int? AgenteId { get; set; }
    public TipoMensaje Tipo { get; set; } = TipoMensaje.Texto;

    public string? Contenido { get; set; }
    [MaxLength(500)] public string? MediaUrl { get; set; }
    [MaxLength(100)] public string? MediaMimeType { get; set; }
    [MaxLength(200)] public string? NombreArchivo { get; set; }
    public long? TamanoBytes { get; set; }
    public double? Latitud { get; set; }
    public double? Longitud { get; set; }
    /// <summary>Datos extra (contacto compartido, botones, respuesta interactiva) en JSON.</summary>
    public string? MetadataJson { get; set; }

    public int? PlantillaId { get; set; }
    public EstadoEntrega Estado { get; set; } = EstadoEntrega.Pendiente;
    [MaxLength(500)] public string? ErrorDetalle { get; set; }

    public DateTime CreadoEn { get; set; }
    public DateTime? EnviadoEn { get; set; }
    public DateTime? EntregadoEn { get; set; }
    public DateTime? LeidoEn { get; set; }

    public Conversacion? Conversacion { get; set; }
}
