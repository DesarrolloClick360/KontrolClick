using KontrolBot.Domain.Entities.Chatbots;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class ConversacionConfiguracion : IEntityTypeConfiguration<Conversacion>
{
    public void Configure(EntityTypeBuilder<Conversacion> b)
    {
        b.ToTable("Conversaciones");
        // Una sola conversación abierta por cliente y chatbot; las cerradas quedan como historial.
        b.HasIndex(c => new { c.ChatbotId, c.ClienteId })
            .IsUnique()
            .HasFilter("\"Estado\" <> 'Cerrada'")
            .HasDatabaseName("UX_Conversaciones_Abierta");
        b.HasIndex(c => new { c.Estado, c.UltimoMensajeEn });
        b.HasIndex(c => c.AgenteAsignadoId);
        b.HasOne<Chatbot>().WithMany().HasForeignKey(c => c.ChatbotId);
        b.HasOne<Cliente>().WithMany().HasForeignKey(c => c.ClienteId);
        b.HasOne<Equipo>().WithMany().HasForeignKey(c => c.EquipoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(c => c.AgenteAsignadoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(c => c.CerradaPorId);
    }
}
