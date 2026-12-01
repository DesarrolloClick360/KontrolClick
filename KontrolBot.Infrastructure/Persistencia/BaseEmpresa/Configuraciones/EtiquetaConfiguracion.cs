using KontrolBot.Domain.Entities.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class EtiquetaConfiguracion : IEntityTypeConfiguration<Etiqueta>
{
    public void Configure(EntityTypeBuilder<Etiqueta> b)
    {
        b.ToTable("Etiquetas");
        b.HasIndex(e => e.Nombre).IsUnique();
    }
}
