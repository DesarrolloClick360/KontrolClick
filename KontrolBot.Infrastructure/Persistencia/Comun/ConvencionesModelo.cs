using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Persistencia.Comun;

/// <summary>Reglas comunes a las dos bases (catálogo y empresa).</summary>
internal static class ConvencionesModelo
{
    public static void Aplicar(ModelConfigurationBuilder configuracion)
    {
        configuracion.Properties<decimal>().HavePrecision(18, 2);
    }

    /// <summary>Se llama al final de OnModelCreating, después de las configuraciones por entidad.</summary>
    public static void Finalizar(ModelBuilder modelo)
    {
        foreach (var entidad in modelo.Model.GetEntityTypes())
        {
            // Enums como texto: legibles en la base y reordenar un enum no corrompe datos.
            foreach (var propiedad in entidad.GetProperties())
            {
                var tipo = Nullable.GetUnderlyingType(propiedad.ClrType) ?? propiedad.ClrType;
                if (tipo.IsEnum)
                {
                    propiedad.SetProviderClrType(typeof(string));
                    propiedad.SetMaxLength(40);
                }
            }

            // Nada se borra en cascada: los registros se desactivan (Activo = false).
            // Un DELETE accidental sobre un cliente no puede llevarse su cartera ni sus conversaciones.
            foreach (var llaveForanea in entidad.GetForeignKeys())
            {
                llaveForanea.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}
