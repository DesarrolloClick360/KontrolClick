using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Clientes;

public class Cliente : EntidadBase
{
    [Required, MaxLength(150)] public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// WhatsApp en formato E.164 (+50255550101). Índice único. Puede ser nulo: con los nombres de usuario de WhatsApp,
    /// Meta puede no compartir el número y solo enviar el BSUID. Siempre hay al menos uno de los dos.
    /// </summary>
    [MaxLength(20)] public string? Telefono { get; set; }
    /// <summary>BSUID de WhatsApp (ej. "GT.1349120865530274"): identificador del usuario para esta empresa. Índice único.</summary>
    [MaxLength(140)] public string? IdentificadorWhatsApp { get; set; }
    [MaxLength(150)] public string? Correo { get; set; }
    /// <summary>ISO 3166-1 alfa-2 (GT, PA, SV). Segmenta avisos regulatorios y define el tipo de identificación fiscal.</summary>
    [Required, MaxLength(2)] public string Pais { get; set; } = "GT";
    /// <summary>NIT (GT, SV), RUC (PA), etc. Se valida según el país en la capa de aplicación.</summary>
    [MaxLength(10)] public string? TipoIdentificacionFiscal { get; set; }
    [MaxLength(30)] public string? IdentificacionFiscal { get; set; }
    /// <summary>Código del cliente en el sistema de la empresa (ERP, Excel). Permite importar cartera sin duplicar clientes.</summary>
    [MaxLength(60)] public string? CodigoExterno { get; set; }
    [MaxLength(500)] public string? Notas { get; set; }

    /// <summary>Nulo = usa la política de recordatorios por defecto del chatbot.</summary>
    public int? PoliticaRecordatorioId { get; set; }

    /// <summary>Consentimiento para recibir campañas (WhatsApp lo exige para mensajes iniciados por la empresa).</summary>
    public bool AceptaMensajes { get; set; }
    public DateTime? FechaConsentimiento { get; set; }
    /// <summary>true si lo creó el chatbot automáticamente en su primer mensaje.</summary>
    public bool CreadoPorBot { get; set; }

    public ICollection<ClienteEtiqueta> Etiquetas { get; set; } = [];
}

public class Etiqueta : EntidadBase
{
    [Required, MaxLength(50)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(7)] public string Color { get; set; } = "#13808B";
}

public class ClienteEtiqueta
{
    public int ClienteId { get; set; }
    public int EtiquetaId { get; set; }
    public Cliente? Cliente { get; set; }
    public Etiqueta? Etiqueta { get; set; }
}
