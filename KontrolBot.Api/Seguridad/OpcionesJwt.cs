using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace KontrolBot.Api.Seguridad;

public sealed class OpcionesJwt
{
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public int MinutosAcceso { get; init; }
    public int DiasRefresh { get; init; }
    public required SymmetricSecurityKey LlaveFirma { get; init; }

    /// <summary>Falla al arrancar si la llave no existe o es corta: mejor no levantar que firmar tokens débiles.</summary>
    public static OpcionesJwt Leer(IConfiguration configuracion)
    {
        var llave = configuracion["Jwt:Key"];
        if (string.IsNullOrWhiteSpace(llave) || Encoding.UTF8.GetByteCount(llave) < 32)
        {
            throw new InvalidOperationException("Jwt:Key debe existir y tener al menos 32 caracteres (configurala con dotnet user-secrets).");
        }

        return new OpcionesJwt
        {
            Issuer = configuracion["Jwt:Issuer"] ?? "KontrolBot.Api",
            Audience = configuracion["Jwt:Audience"] ?? "KontrolBot.Client",
            MinutosAcceso = configuracion.GetValue("Jwt:MinutosAcceso", 15),
            DiasRefresh = configuracion.GetValue("Jwt:DiasRefresh", 7),
            LlaveFirma = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(llave)),
        };
    }
}
