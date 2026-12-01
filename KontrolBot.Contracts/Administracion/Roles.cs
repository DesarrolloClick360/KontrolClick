using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Contracts.Administracion;

public sealed record PermisoDto(string Codigo, ModuloSistema Modulo, AccionPermiso Accion, string? Descripcion);

public sealed record RolDto(
    int Id,
    string Nombre,
    string? Descripcion,
    bool EsSistema,
    int UsuariosActivos,
    IReadOnlyList<string> Permisos);

public sealed record GuardarRolSolicitud(
    [Required, MaxLength(60)] string Nombre,
    [MaxLength(250)] string? Descripcion,
    [Required] IReadOnlyList<string> Permisos);
