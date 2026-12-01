namespace KontrolBot.Domain.Entities.Comun;

/// <summary>Bloqueo por intentos fallidos: tras 5 fallos seguidos la cuenta queda bloqueada 15 minutos.</summary>
public static class PoliticaAcceso
{
    public const int MaximoIntentos = 5;
    public static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);
    public const int LargoMinimoPassword = 10;

    public static bool EstaBloqueada(ICuentaAcceso cuenta, DateTime ahoraUtc) =>
        cuenta.BloqueadoHasta.HasValue && cuenta.BloqueadoHasta.Value > ahoraUtc;

    public static void RegistrarFallo(ICuentaAcceso cuenta, DateTime ahoraUtc)
    {
        cuenta.IntentosFallidos++;
        if (cuenta.IntentosFallidos >= MaximoIntentos)
        {
            cuenta.BloqueadoHasta = ahoraUtc.Add(DuracionBloqueo);
            cuenta.IntentosFallidos = 0;
        }
    }

    public static void RegistrarExito(ICuentaAcceso cuenta, DateTime ahoraUtc)
    {
        cuenta.IntentosFallidos = 0;
        cuenta.BloqueadoHasta = null;
        cuenta.UltimoAcceso = ahoraUtc;
    }

    /// <summary>Valida la contraseña nueva. Lanza ReglaNegocioException si no cumple.</summary>
    public static void ValidarPasswordNueva(string nueva, string? actual = null)
    {
        if (string.IsNullOrWhiteSpace(nueva) || nueva.Length < LargoMinimoPassword)
        {
            throw new ReglaNegocioException($"La contraseña debe tener al menos {LargoMinimoPassword} caracteres.");
        }

        if (actual is not null && string.Equals(nueva, actual, StringComparison.Ordinal))
        {
            throw new ReglaNegocioException("La contraseña nueva debe ser distinta de la actual.");
        }

        if (!nueva.Any(char.IsLetter) || !nueva.Any(char.IsDigit))
        {
            throw new ReglaNegocioException("La contraseña debe combinar letras y números.");
        }
    }
}
