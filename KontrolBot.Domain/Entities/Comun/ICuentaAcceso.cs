namespace KontrolBot.Domain.Entities.Comun;

/// <summary>Cuenta que inicia sesión con contraseña: usuario de empresa o usuario master de la plataforma.</summary>
public interface ICuentaAcceso
{
    string PasswordHash { get; set; }
    bool DebeCambiarPassword { get; set; }
    int IntentosFallidos { get; set; }
    DateTime? BloqueadoHasta { get; set; }
    DateTime? UltimoAcceso { get; set; }
    bool Activo { get; set; }
}
