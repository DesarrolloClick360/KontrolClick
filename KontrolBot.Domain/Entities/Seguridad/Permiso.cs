using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Seguridad;

/// <summary>Catálogo fijo (seed): una fila por módulo y acción. El código viaja como claim en el JWT.</summary>
public class Permiso
{
    public int Id { get; set; }
    public ModuloSistema Modulo { get; set; }
    public AccionPermiso Accion { get; set; }
    /// <summary>Ej.: "Tickets.Editar".</summary>
    [Required, MaxLength(60)] public string Codigo { get; set; } = string.Empty;
    [MaxLength(250)] public string? Descripcion { get; set; }

    public ICollection<RolPermiso> Roles { get; set; } = [];
}
