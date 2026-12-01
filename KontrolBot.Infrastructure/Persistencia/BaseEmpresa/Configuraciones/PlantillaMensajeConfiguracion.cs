using KontrolBot.Domain.Entities.Campanas;
using KontrolBot.Domain.Entities.Chatbots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class PlantillaMensajeConfiguracion : IEntityTypeConfiguration<PlantillaMensaje>
{
    public void Configure(EntityTypeBuilder<PlantillaMensaje> b)
    {
        b.ToTable("PlantillasMensaje");
        b.HasIndex(p => new { p.ChatbotId, p.NombrePlantilla, p.Idioma }).IsUnique();
        b.HasOne<Chatbot>().WithMany().HasForeignKey(p => p.ChatbotId);
    }
}
