using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Chatbots;

/// <summary>Una empresa puede tener varios chatbots (uno por número de WhatsApp).</summary>
public class Chatbot : EntidadBase
{
    [Required, MaxLength(100)] public string Nombre { get; set; } = string.Empty;
    [MaxLength(250)] public string? Descripcion { get; set; }
    [MaxLength(20)] public string? NumeroWhatsApp { get; set; }

    [MaxLength(1000)] public string MensajeBienvenida { get; set; } = "Hola, ¿en qué podemos ayudarte?";
    [MaxLength(1000)] public string? MensajeFueraHorario { get; set; }
    [MaxLength(1000)] public string MensajeNoEntendido { get; set; } = "No entendí tu mensaje. Elige una de las opciones.";
    public TimeOnly? HorarioInicio { get; set; }
    public TimeOnly? HorarioFin { get; set; }

    public CanalMensajeria? Canal { get; set; }
    public ICollection<ChatbotOpcion> Opciones { get; set; } = [];
}

/// <summary>Opción del menú del bot (sin IA): palabras clave, respuesta fija y/o derivación a un equipo.</summary>
public class ChatbotOpcion : EntidadBase
{
    public int ChatbotId { get; set; }
    public int Orden { get; set; }
    [Required, MaxLength(60)] public string Titulo { get; set; } = string.Empty;
    /// <summary>Palabras que activan la opción, separadas por coma.</summary>
    [MaxLength(300)] public string? PalabrasClave { get; set; }
    [MaxLength(1000)] public string? Respuesta { get; set; }
    public bool EscalaAAgente { get; set; }
    public int? EquipoDestinoId { get; set; }

    public Chatbot? Chatbot { get; set; }
}

/// <summary>
/// Conexión con el proveedor de mensajería. El token va CIFRADO. El App Secret y el token de verificación del webhook
/// son de la plataforma (una sola app de Meta para todas las empresas) y viven en la configuración, no aquí.
/// </summary>
public class CanalMensajeria : EntidadBase
{
    public int ChatbotId { get; set; }
    public ProveedorMensajeria Proveedor { get; set; } = ProveedorMensajeria.MetaCloudApi;
    [MaxLength(60)] public string? PhoneNumberId { get; set; }
    [MaxLength(60)] public string? CuentaNegocioId { get; set; }
    [MaxLength(20)] public string ApiVersion { get; set; } = "v25.0";
    public string? AccessTokenCifrado { get; set; }
    public DateTime? UltimaVerificacion { get; set; }

    public Chatbot? Chatbot { get; set; }
}
