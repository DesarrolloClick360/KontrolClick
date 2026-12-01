using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class UsuarioEquipoConfiguracion : IEntityTypeConfiguration<UsuarioEquipo>
{
    public void Configure(EntityTypeBuilder<UsuarioEquipo> b)
    {
        b.ToTable("UsuariosEquipos");
        b.HasKey(x => new { x.UsuarioId, x.EquipoId });
        b.HasOne(x => x.Equipo).WithMany(e => e.Miembros).HasForeignKey(x => x.EquipoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(x => x.UsuarioId);
    }
}
