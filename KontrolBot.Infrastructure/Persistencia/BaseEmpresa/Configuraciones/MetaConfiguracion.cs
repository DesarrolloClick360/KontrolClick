using KontrolBot.Domain.Entities.Metricas;
using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class MetaConfiguracion : IEntityTypeConfiguration<Meta>
{
    public void Configure(EntityTypeBuilder<Meta> b)
    {
        b.ToTable("Metas");
        b.HasIndex(m => new { m.Periodo, m.Alcance, m.Metrica });
        b.HasOne<Equipo>().WithMany().HasForeignKey(m => m.EquipoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(m => m.AgenteId);
    }
}
