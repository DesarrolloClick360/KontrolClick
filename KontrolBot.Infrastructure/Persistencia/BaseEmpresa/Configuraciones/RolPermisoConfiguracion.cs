using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class RolPermisoConfiguracion : IEntityTypeConfiguration<RolPermiso>
{
    public void Configure(EntityTypeBuilder<RolPermiso> b)
    {
        b.ToTable("RolesPermisos");
        b.HasKey(x => new { x.RolId, x.PermisoId });
        b.HasOne(x => x.Rol).WithMany(r => r.Permisos).HasForeignKey(x => x.RolId);
        b.HasOne(x => x.Permiso).WithMany(p => p.Roles).HasForeignKey(x => x.PermisoId);
    }
}
