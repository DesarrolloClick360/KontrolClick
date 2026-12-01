using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Plataforma;

/// <summary>
/// Vive en el CATALOGO. Bandeja de entrada de webhooks: se guarda tal cual llegó (ya con la firma validada),
/// se responde 200 a Meta al instante y un proceso en segundo plano lo trabaja. Si la Api se cae a la mitad,
/// nada se pierde: el evento sigue pendiente. También sirve para auditar y reprocesar.
/// </summary>
public class EventoWebhook
{
    public long Id { get; set; }
    [Required, MaxLength(20)] public string Proveedor { get; set; } = "meta";
    /// <summary>Solo para buscar rápido; el enrutamiento real se hace al procesar.</summary>
    [MaxLength(60)] public string? PhoneNumberId { get; set; }
    [Required] public string Payload { get; set; } = string.Empty;

    public EstadoEventoWebhook Estado { get; set; } = EstadoEventoWebhook.Pendiente;
    public int Intentos { get; set; }
    public DateTime RecibidoEn { get; set; }
    public DateTime ProximoIntentoEn { get; set; }
    public DateTime? ProcesadoEn { get; set; }
    [MaxLength(2000)] public string? UltimoError { get; set; }
}
