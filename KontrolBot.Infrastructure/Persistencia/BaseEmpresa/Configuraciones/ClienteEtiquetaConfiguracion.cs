using KontrolBot.Domain.Entities.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class ClienteEtiquetaConfiguracion : IEntityTypeConfiguration<ClienteEtiqueta>
{
    public void Configure(EntityTypeBuilder<ClienteEtiqueta> b)
    {
        b.ToTable("ClientesEtiquetas");
        b.HasKey(x => new { x.ClienteId, x.EtiquetaId });
        b.HasOne(x => x.Cliente).WithMany(c => c.Etiquetas).HasForeignKey(x => x.ClienteId);
        b.HasOne(x => x.Etiqueta).WithMany().HasForeignKey(x => x.EtiquetaId);
    }
}
