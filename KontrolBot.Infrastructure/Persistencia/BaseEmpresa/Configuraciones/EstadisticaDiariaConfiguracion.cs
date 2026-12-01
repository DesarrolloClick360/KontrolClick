using KontrolBot.Domain.Entities.Chatbots;
using KontrolBot.Domain.Entities.Metricas;
using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class EstadisticaDiariaConfiguracion : IEntityTypeConfiguration<EstadisticaDiaria>
{
    public void Configure(EntityTypeBuilder<EstadisticaDiaria> b)
    {
        b.ToTable("EstadisticasDiarias");
        // Dimensiones nulas = total general; NULLS NOT DISTINCT para que el total del día también sea único.
        b.HasIndex(e => new { e.Fecha, e.ChatbotId, e.EquipoId, e.AgenteId }).IsUnique().AreNullsDistinct(false);
        b.HasOne<Chatbot>().WithMany().HasForeignKey(e => e.ChatbotId);
        b.HasOne<Equipo>().WithMany().HasForeignKey(e => e.EquipoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(e => e.AgenteId);
    }
}
