using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Auditoria;

/// <summary>Solo se inserta, nunca se edita ni se borra. Campos pedidos: usuario, fecha y hora, acción, resultado, observaciones.</summary>
public class RegistroAuditoria
{
    public long Id { get; set; }
    public int? UsuarioId { get; set; }
    /// <summary>Copia del nombre al momento de la acción (también cubre intentos de login sin usuario).</summary>
    [MaxLength(150)] public string? UsuarioNombre { get; set; }
    public DateTime FechaHoraUtc { get; set; }
    public ModuloSistema Modulo { get; set; }
    [Required, MaxLength(150)] public string Accion { get; set; } = string.Empty;
    [MaxLength(60)] public string? Entidad { get; set; }
    [MaxLength(40)] public string? EntidadId { get; set; }
    public ResultadoAuditoria Resultado { get; set; } = ResultadoAuditoria.Exitoso;
    [MaxLength(1000)] public string? Observaciones { get; set; }
    [MaxLength(45)] public string? DireccionIp { get; set; }
}
