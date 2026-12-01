using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Chatbots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class PoliticaRecordatorioConfiguracion : IEntityTypeConfiguration<PoliticaRecordatorio>
{
    public void Configure(EntityTypeBuilder<PoliticaRecordatorio> b)
    {
        b.ToTable("PoliticasRecordatorio");
        // Una sola política por defecto por chatbot.
        b.HasIndex(p => p.ChatbotId)
            .IsUnique()
            .HasFilter("\"PorDefecto\"")
            .HasDatabaseName("UX_PoliticasRecordatorio_PorDefecto");
        b.HasOne<Chatbot>().WithMany().HasForeignKey(p => p.ChatbotId);
    }
}
