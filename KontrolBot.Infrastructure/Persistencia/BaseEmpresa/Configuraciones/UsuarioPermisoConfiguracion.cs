using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class UsuarioPermisoConfiguracion : IEntityTypeConfiguration<UsuarioPermiso>
{
    public void Configure(EntityTypeBuilder<UsuarioPermiso> b)
    {
        b.ToTable("UsuariosPermisos");
        b.HasKey(x => new { x.UsuarioId, x.PermisoId });
        b.HasOne(x => x.Usuario).WithMany(u => u.PermisosPersonalizados).HasForeignKey(x => x.UsuarioId);
        b.HasOne(x => x.Permiso).WithMany().HasForeignKey(x => x.PermisoId);
    }
}
