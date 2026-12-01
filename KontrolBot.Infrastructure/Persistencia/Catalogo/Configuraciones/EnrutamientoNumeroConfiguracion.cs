using KontrolBot.Domain.Entities.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.Catalogo.Configuraciones;

internal sealed class EnrutamientoNumeroConfiguracion : IEntityTypeConfiguration<EnrutamientoNumero>
{
    public void Configure(EntityTypeBuilder<EnrutamientoNumero> b)
    {
        b.ToTable("EnrutamientosNumero");
        b.HasIndex(e => e.PhoneNumberId).IsUnique();
        b.HasOne(e => e.Empresa).WithMany().HasForeignKey(e => e.EmpresaId);
    }
}
