namespace KontrolBot.Contracts.Seguridad;

/// <summary>Nombres de claims del JWT. Compartidos con el cliente Blazor.</summary>
public static class ClaimsKontrol
{
    public const string UsuarioId = "sub";
    public const string Nombre = "name";
    public const string Correo = "email";
    /// <summary>"master" o "empresa".</summary>
    public const string Tipo = "tipo";
    public const string EmpresaId = "empresa_id";
    public const string EmpresaCodigo = "empresa";
    public const string Rol = "rol";
    /// <summary>Código "Modulo.Accion", ej. "Tickets.Editar". Uno por permiso efectivo.</summary>
    public const string Permiso = "permiso";
    public const string DebeCambiarPassword = "cambiar_password";
}

public static class TiposSesion
{
    public const string Master = "master";
    public const string Empresa = "empresa";
}

public static class Politicas
{
    public const string Master = "Master";
    public const string Empresa = "Empresa";
}
