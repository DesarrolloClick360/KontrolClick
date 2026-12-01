using KontrolBot.Domain.Entities.Campanas;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Conversaciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class CampanaDestinatarioConfiguracion : IEntityTypeConfiguration<CampanaDestinatario>
{
    public void Configure(EntityTypeBuilder<CampanaDestinatario> b)
    {
        b.ToTable("CampanasDestinatarios");
        b.HasIndex(d => new { d.CampanaId, d.ClienteId }).IsUnique();
        b.Property(d => d.VariablesJson).HasColumnType("jsonb");
        b.HasOne(d => d.Campana).WithMany(c => c.Destinatarios).HasForeignKey(d => d.CampanaId);
        b.HasOne<Cliente>().WithMany().HasForeignKey(d => d.ClienteId);
        b.HasOne<Mensaje>().WithMany().HasForeignKey(d => d.MensajeId);
    }
}
