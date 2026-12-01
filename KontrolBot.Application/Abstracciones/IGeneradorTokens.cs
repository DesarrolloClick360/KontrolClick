using System.Security.Claims;

namespace KontrolBot.Application.Abstracciones;

public sealed record TokenAcceso(string Token, DateTime ExpiraEn);

/// <summary>Firma el JWT de acceso. Lo implementa la Api (es quien conoce la llave).</summary>
public interface IGeneradorTokens
{
    TokenAcceso GenerarAcceso(IReadOnlyCollection<Claim> claims);

    TimeSpan VigenciaRefresh { get; }
}
