using System.Security.Claims;
using KontrolBot.Application.Abstracciones;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace KontrolBot.Api.Seguridad;

public sealed class GeneradorTokensJwt(OpcionesJwt opciones, TimeProvider reloj) : IGeneradorTokens
{
    private readonly JsonWebTokenHandler _manejador = new();

    public TimeSpan VigenciaRefresh => TimeSpan.FromDays(opciones.DiasRefresh);

    public TokenAcceso GenerarAcceso(IReadOnlyCollection<Claim> claims)
    {
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var expira = ahora.AddMinutes(opciones.MinutosAcceso);
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = opciones.Issuer,
            Audience = opciones.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = expira,
            SigningCredentials = new SigningCredentials(opciones.LlaveFirma, SecurityAlgorithms.HmacSha256),
        };
        return new TokenAcceso(_manejador.CreateToken(descriptor), expira);
    }
}
