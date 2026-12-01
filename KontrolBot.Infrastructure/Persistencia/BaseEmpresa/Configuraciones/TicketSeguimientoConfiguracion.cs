using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Domain.Entities.Tickets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class TicketSeguimientoConfiguracion : IEntityTypeConfiguration<TicketSeguimiento>
{
    public void Configure(EntityTypeBuilder<TicketSeguimiento> b)
    {
        b.ToTable("TicketsSeguimientos");
        b.HasIndex(s => new { s.TicketId, s.Fecha });
        b.HasOne(s => s.Ticket).WithMany(t => t.Seguimientos).HasForeignKey(s => s.TicketId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(s => s.UsuarioId);
    }
}
