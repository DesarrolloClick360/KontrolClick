using KontrolBot.Domain.Entities.Campanas;
using KontrolBot.Domain.Entities.Cartera;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class PasoRecordatorioConfiguracion : IEntityTypeConfiguration<PasoRecordatorio>
{
    public void Configure(EntityTypeBuilder<PasoRecordatorio> b)
    {
        b.ToTable("PasosRecordatorio");
        b.HasIndex(p => new { p.PoliticaRecordatorioId, p.DiasRespectoVencimiento }).IsUnique();
        b.HasOne(p => p.Politica).WithMany(p => p.Pasos).HasForeignKey(p => p.PoliticaRecordatorioId);
        b.HasOne<PlantillaMensaje>().WithMany().HasForeignKey(p => p.PlantillaId);
    }
}
