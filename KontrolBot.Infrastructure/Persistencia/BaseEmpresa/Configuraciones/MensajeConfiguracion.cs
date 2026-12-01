using KontrolBot.Domain.Entities.Campanas;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class MensajeConfiguracion : IEntityTypeConfiguration<Mensaje>
{
    public void Configure(EntityTypeBuilder<Mensaje> b)
    {
        b.ToTable("Mensajes");
        b.HasIndex(m => new { m.ConversacionId, m.CreadoEn });
        // El webhook de Meta puede repetir el mismo evento: el wamid evita duplicados.
        b.HasIndex(m => m.ExternalId).IsUnique().HasFilter("\"ExternalId\" IS NOT NULL");
        b.HasOne(m => m.Conversacion).WithMany(c => c.Mensajes).HasForeignKey(m => m.ConversacionId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(m => m.AgenteId);
        b.HasOne<PlantillaMensaje>().WithMany().HasForeignKey(m => m.PlantillaId);
    }
}
