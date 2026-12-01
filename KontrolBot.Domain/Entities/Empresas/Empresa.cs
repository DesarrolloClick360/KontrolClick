using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Empresas;

/// <summary>
/// Vive en la base de CATALOGO (una sola). Reemplaza a Empresa + Tenant de KontrolOne.
/// Nunca debe viajar al cliente Blazor: exponer solo un DTO sin ConnectionString.
/// </summary>
public class Empresa : EntidadBase
{
    /// <summary>Identificador corto y único (subdominio o código de login), ej. "egroup".</summary>
    [Required, MaxLength(40)] public string Codigo { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string RazonSocial { get; set; } = string.Empty;
    [MaxLength(200)] public string? NombreComercial { get; set; }
    [MaxLength(20)] public string? Nit { get; set; }
    [MaxLength(150)] public string? Correo { get; set; }
    [MaxLength(20)] public string? Telefono { get; set; }
    [MaxLength(500)] public string? LogoUrl { get; set; }

    public PlanSuscripcion Plan { get; set; } = PlanSuscripcion.Basico;
    public EstadoEmpresa Estado { get; set; } = EstadoEmpresa.Activa;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public int MaxUsuarios { get; set; } = 5;
    public int MaxChatbots { get; set; } = 1;

    [MaxLength(60)] public string ZonaHoraria { get; set; } = "America/Guatemala";
    /// <summary>ISO 3166-1 alfa-2 del país sede.</summary>
    [MaxLength(2)] public string Pais { get; set; } = "GT";
    /// <summary>Moneda predeterminada para formularios y reportes. Cada documento de cartera lleva su propia moneda.</summary>
    [MaxLength(3)] public string Moneda { get; set; } = "GTQ";

    /// <summary>Cadena de conexión de la base de la empresa, CIFRADA (Data Protection / Key Vault).</summary>
    [Required] public string ConnectionStringCifrada { get; set; } = string.Empty;
}
