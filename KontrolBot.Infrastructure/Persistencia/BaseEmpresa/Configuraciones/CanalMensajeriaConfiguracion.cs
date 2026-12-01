using KontrolBot.Domain.Entities.Chatbots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class CanalMensajeriaConfiguracion : IEntityTypeConfiguration<CanalMensajeria>
{
    public void Configure(EntityTypeBuilder<CanalMensajeria> b)
    {
        b.ToTable("CanalesMensajeria");
        b.HasIndex(c => c.ChatbotId).IsUnique();
        b.HasIndex(c => c.PhoneNumberId).IsUnique();
        b.HasOne(c => c.Chatbot).WithOne(c => c.Canal).HasForeignKey<CanalMensajeria>(c => c.ChatbotId);
    }
}
