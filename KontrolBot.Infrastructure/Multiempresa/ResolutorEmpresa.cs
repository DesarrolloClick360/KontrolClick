using System.Linq.Expressions;
using KontrolBot.Application.Abstracciones;
using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Empresas;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Multiempresa;

/// <summary>
/// Busca la empresa en el catálogo y la fija en el ContextoEmpresa del scope.
/// Para operar (login, solicitudes, webhooks) solo sirven empresas activas y con licencia vigente.
/// </summary>
public sealed class ResolutorEmpresa(
    CatalogoDbContext catalogo,
    IProtectorSecretos protector,
    ContextoEmpresa contexto,
    TimeProvider reloj)
{
    public Task<bool> EstablecerPorCodigoAsync(string codigo, CancellationToken ct = default)
    {
        var normalizado = codigo.Trim().ToLowerInvariant();
        return EstablecerAsync(e => e.Codigo == normalizado, soloOperativas: true, ct);
    }

    public Task<bool> EstablecerPorIdAsync(int empresaId, CancellationToken ct = default) =>
        EstablecerAsync(e => e.Id == empresaId, soloOperativas: true, ct);

    /// <summary>Panel master y migraciones: abre la base aunque la empresa esté suspendida o vencida.</summary>
    internal Task<bool> EstablecerParaAdministracionAsync(int empresaId, CancellationToken ct = default) =>
        EstablecerAsync(e => e.Id == empresaId, soloOperativas: false, ct);

    private async Task<bool> EstablecerAsync(Expression<Func<Empresa, bool>> filtro, bool soloOperativas, CancellationToken ct)
    {
        var consulta = catalogo.Empresas.AsNoTracking().Where(filtro).Where(e => e.Activo);
        if (soloOperativas)
        {
            var ahora = reloj.GetUtcNow().UtcDateTime;
            consulta = consulta.Where(e =>
                e.Estado == EstadoEmpresa.Activa && (e.FechaVencimiento == null || e.FechaVencimiento > ahora));
        }

        var empresa = await consulta
            .Select(e => new { e.Id, e.Codigo, e.ZonaHoraria, e.Moneda, e.Pais, e.ConnectionStringCifrada })
            .FirstOrDefaultAsync(ct);

        if (empresa is null)
        {
            return false;
        }

        contexto.Establecer(new EmpresaResuelta(
            empresa.Id,
            empresa.Codigo,
            empresa.ZonaHoraria,
            empresa.Moneda,
            empresa.Pais,
            protector.Descifrar(empresa.ConnectionStringCifrada)));
        return true;
    }
}
