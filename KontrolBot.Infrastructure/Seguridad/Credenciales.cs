using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace KontrolBot.Infrastructure.Seguridad;

/// <summary>Hash de contraseñas con BCrypt (costo 12).</summary>
internal static class HasherPassword
{
    private const int Costo = 12;

    // Se verifica contra este hash cuando el usuario no existe, para que la respuesta tarde lo mismo
    // y no se pueda adivinar qué correos están registrados midiendo el tiempo.
    private static readonly Lazy<string> HashFicticio = new(() => BCrypt.Net.BCrypt.HashPassword("kontrolbot-cuenta-inexistente", Costo));

    public static string Hashear(string password) => BCrypt.Net.BCrypt.HashPassword(password, Costo);

    public static bool Verificar(string password, string? hash)
    {
        if (string.IsNullOrEmpty(hash))
        {
            BCrypt.Net.BCrypt.Verify(password, HashFicticio.Value);
            return false;
        }

        try
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}

/// <summary>Refresh tokens opacos: al cliente va el valor; en la base solo el SHA-256.</summary>
internal static class TokensRefresh
{
    public static (string Plano, string Hash) Generar()
    {
        var plano = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(64));
        return (plano, Hashear(plano));
    }

    public static string Hashear(string plano) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(plano)));
}

internal static class GeneradorPasswordTemporal
{
    // Sin caracteres ambiguos (0/O, 1/l/I) para que se pueda dictar por teléfono.
    private const string Letras = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz";
    private const string Numeros = "23456789";

    /// <summary>12 caracteres que siempre cumplen la política (letras y números).</summary>
    public static string Generar() =>
        RandomNumberGenerator.GetString(Letras, 8) + RandomNumberGenerator.GetString(Numeros, 4);
}

internal static class Normalizar
{
    public static string Correo(string correo) => correo.Trim().ToLowerInvariant();

    public static string? Recortar(string? valor, int largo) =>
        valor is null || valor.Length <= largo ? valor : valor[..largo];

    /// <summary>Npgsql exige UTC en timestamptz: una fecha sin zona se toma como UTC.</summary>
    public static DateTime? ComoUtc(DateTime? fecha) => fecha switch
    {
        null => null,
        { Kind: DateTimeKind.Utc } f => f,
        { Kind: DateTimeKind.Unspecified } f => DateTime.SpecifyKind(f, DateTimeKind.Utc),
        { } f => f.ToUniversalTime(),
    };
}
