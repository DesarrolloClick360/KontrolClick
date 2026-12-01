using KontrolBot.Domain.Entities.Plataforma;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.Catalogo.Configuraciones;

internal sealed class EventoWebhookConfiguracion : IEntityTypeConfiguration<EventoWebhook>
{
    public void Configure(EntityTypeBuilder<EventoWebhook> b)
    {
        b.ToTable("EventosWebhook");
        // text y no jsonb: un payload raro nunca debe impedir guardar el evento (Meta reintentaría sin fin).
        b.Property(e => e.Payload).HasColumnType("text");
        b.HasIndex(e => new { e.Estado, e.ProximoIntentoEn });
        b.HasIndex(e => e.RecibidoEn);
    }
}
