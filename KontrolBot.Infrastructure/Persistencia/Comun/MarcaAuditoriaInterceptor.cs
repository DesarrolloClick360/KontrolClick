using KontrolBot.Application.Abstracciones;
using KontrolBot.Domain.Entities.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace KontrolBot.Infrastructure.Persistencia.Comun;

/// <summary>
/// Completa CreadoEn / CreadoPorId / ActualizadoEn / ActualizadoPorId al guardar.
/// Usa TimeProvider (no DateTime.UtcNow) para poder probarlo. Sin usuario (catálogo, webhooks, procesos) los Id quedan nulos.
/// </summary>
public sealed class MarcaAuditoriaInterceptor(TimeProvider reloj, IUsuarioActual? usuarioActual) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Marcar(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Marcar(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Marcar(DbContext? contexto)
    {
        if (contexto is null)
        {
            return;
        }

        var ahora = reloj.GetUtcNow().UtcDateTime;
        var usuarioId = usuarioActual?.UsuarioId;

        foreach (var entrada in contexto.ChangeTracker.Entries())
        {
            if (entrada.State == EntityState.Added && entrada.Entity is IMarcaCreacion creacion && creacion.CreadoEn == default)
            {
                creacion.CreadoEn = ahora;
            }

            if (entrada.Entity is not EntidadBase entidad)
            {
                continue;
            }

            if (entrada.State == EntityState.Added)
            {
                entidad.CreadoPorId ??= usuarioId;
            }
            else if (entrada.State == EntityState.Modified)
            {
                entidad.ActualizadoEn = ahora;
                entidad.ActualizadoPorId = usuarioId;
            }
        }
    }
}
