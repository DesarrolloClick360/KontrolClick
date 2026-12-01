using KontrolBot.Domain.Entities.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.Catalogo.Configuraciones;

internal sealed class EmpresaConfiguracion : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> b)
    {
        // El código forma parte del nombre de la base y del login: solo minúsculas, números y guion bajo.
        b.ToTable("Empresas", t => t.HasCheckConstraint("CK_Empresas_Codigo", "\"Codigo\" ~ '^[a-z0-9_]+$'"));
        b.HasIndex(e => e.Codigo).IsUnique();
    }
}
