using KontrolBot.Domain.Entities.Plataforma;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.Catalogo.Configuraciones;

internal sealed class UsuarioMasterConfiguracion : IEntityTypeConfiguration<UsuarioMaster>
{
    public void Configure(EntityTypeBuilder<UsuarioMaster> b)
    {
        b.ToTable("UsuariosMaster");
        b.HasIndex(u => u.Correo).IsUnique();
    }
}

internal sealed class RefreshTokenMasterConfiguracion : IEntityTypeConfiguration<RefreshTokenMaster>
{
    public void Configure(EntityTypeBuilder<RefreshTokenMaster> b)
    {
        b.ToTable("RefreshTokensMaster");
        b.HasIndex(t => t.TokenHash).IsUnique();
        b.HasOne(t => t.UsuarioMaster).WithMany(u => u.RefreshTokens).HasForeignKey(t => t.UsuarioMasterId);
    }
}
