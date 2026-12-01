using KontrolBot.Domain.Entities.Chatbots;
using KontrolBot.Domain.Entities.Organizacion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class ChatbotOpcionConfiguracion : IEntityTypeConfiguration<ChatbotOpcion>
{
    public void Configure(EntityTypeBuilder<ChatbotOpcion> b)
    {
        b.ToTable("ChatbotOpciones");
        b.HasIndex(o => new { o.ChatbotId, o.Orden });
        b.HasOne(o => o.Chatbot).WithMany(c => c.Opciones).HasForeignKey(o => o.ChatbotId);
        b.HasOne<Equipo>().WithMany().HasForeignKey(o => o.EquipoDestinoId);
    }
}
