using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Entities.Empresas;

/// <summary>
/// Vive en el CATALOGO. Meta envía los webhooks de todos los números a una sola URL:
/// con el PhoneNumberId del mensaje se sabe a qué empresa (y a qué chatbot dentro de su base) pertenece.
/// </summary>
public class EnrutamientoNumero : EntidadBase
{
    public int EmpresaId { get; set; }
    /// <summary>Id del número en Meta. Índice único.</summary>
    [Required, MaxLength(60)] public string PhoneNumberId { get; set; } = string.Empty;
    [MaxLength(20)] public string? NumeroWhatsApp { get; set; }
    /// <summary>Id del Chatbot en la base de la empresa (sin FK: está en otra base).</summary>
    public int ChatbotId { get; set; }

    public Empresa? Empresa { get; set; }
}
