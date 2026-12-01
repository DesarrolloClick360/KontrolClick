using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class EquipoConfiguracion : IEntityTypeConfiguration<Equipo>
{
    public void Configure(EntityTypeBuilder<Equipo> b)
    {
        b.ToTable("Equipos");
        b.HasIndex(e => e.Nombre).IsUnique();
        b.HasOne<Usuario>().WithMany().HasForeignKey(e => e.ResponsableId);
    }
}
