using KontrolBot.Application.Abstracciones;

namespace KontrolBot.Infrastructure.Multiempresa;

internal sealed record EmpresaResuelta(int Id, string Codigo, string ZonaHoraria, string Moneda, string Pais, string ConnectionString);

/// <summary>Scoped. La cadena de conexión descifrada nunca sale de Infrastructure.</summary>
public sealed class ContextoEmpresa(TimeProvider reloj) : IContextoEmpresa
{
    private EmpresaResuelta? _empresa;

    public bool Resuelta => _empresa is not null;
    public int EmpresaId => Actual.Id;
    public string Codigo => Actual.Codigo;
    public string ZonaHoraria => Actual.ZonaHoraria;
    public string Moneda => Actual.Moneda;
    public string Pais => Actual.Pais;

    internal string ConnectionString => Actual.ConnectionString;

    private EmpresaResuelta Actual =>
        _empresa ?? throw new InvalidOperationException("No hay empresa establecida en este scope.");

    public DateOnly Hoy()
    {
        var zona = TimeZoneInfo.FindSystemTimeZoneById(ZonaHoraria);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(reloj.GetUtcNow(), zona).DateTime);
    }

    internal void Establecer(EmpresaResuelta empresa)
    {
        if (_empresa is not null && _empresa.Id != empresa.Id)
        {
            throw new InvalidOperationException("La empresa de este scope ya fue establecida y no se puede cambiar.");
        }

        _empresa = empresa;
    }
}
