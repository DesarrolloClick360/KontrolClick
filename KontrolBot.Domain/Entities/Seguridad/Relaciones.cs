namespace KontrolBot.Domain.Entities.Seguridad;

// Llave compuesta en cada una (Fluent API: HasKey(x => new { x.A, x.B })).

public class UsuarioRol
{
    public int UsuarioId { get; set; }
    public int RolId { get; set; }
    public Usuario? Usuario { get; set; }
    public Rol? Rol { get; set; }
}

public class RolPermiso
{
    public int RolId { get; set; }
    public int PermisoId { get; set; }
    public Rol? Rol { get; set; }
    public Permiso? Permiso { get; set; }
}

/// <summary>Excepción por usuario sobre sus roles: concede (true) o quita (false) un permiso puntual.</summary>
public class UsuarioPermiso
{
    public int UsuarioId { get; set; }
    public int PermisoId { get; set; }
    public bool Concedido { get; set; } = true;
    public Usuario? Usuario { get; set; }
    public Permiso? Permiso { get; set; }
}
