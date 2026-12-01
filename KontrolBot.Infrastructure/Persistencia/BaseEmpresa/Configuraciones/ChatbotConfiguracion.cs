using KontrolBot.Domain.Entities.Chatbots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class ChatbotConfiguracion : IEntityTypeConfiguration<Chatbot>
{
    public void Configure(EntityTypeBuilder<Chatbot> b)
    {
        b.ToTable("Chatbots");
        b.HasIndex(c => c.NumeroWhatsApp).IsUnique();
    }
}
