using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Domain.Entities.Tickets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class TicketConfiguracion : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> b)
    {
        b.ToTable("Tickets");
        b.HasIndex(t => new { t.Estado, t.Prioridad });
        b.HasIndex(t => t.AgenteId);
        b.HasOne<Cliente>().WithMany().HasForeignKey(t => t.ClienteId);
        b.HasOne<Conversacion>().WithMany().HasForeignKey(t => t.ConversacionId);
        b.HasOne<Equipo>().WithMany().HasForeignKey(t => t.EquipoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(t => t.AgenteId);
    }
}
