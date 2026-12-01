using KontrolBot.Domain.Entities.Campanas;
using KontrolBot.Domain.Entities.Chatbots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class CampanaConfiguracion : IEntityTypeConfiguration<Campana>
{
    public void Configure(EntityTypeBuilder<Campana> b)
    {
        b.ToTable("Campanas");
        b.HasIndex(c => new { c.Estado, c.ProgramadaPara });
        b.HasOne<Chatbot>().WithMany().HasForeignKey(c => c.ChatbotId);
        b.HasOne(c => c.Plantilla).WithMany().HasForeignKey(c => c.PlantillaId);
    }
}
