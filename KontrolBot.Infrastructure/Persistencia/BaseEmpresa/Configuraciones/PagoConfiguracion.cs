using KontrolBot.Domain.Entities.Cartera;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class PagoConfiguracion : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> b)
    {
        b.ToTable("Pagos", t => t.HasCheckConstraint("CK_Pagos_Monto", "\"Monto\" > 0"));
        b.HasIndex(p => new { p.ClienteId, p.FechaPago });
        b.HasIndex(p => p.CodigoExterno).IsUnique().HasFilter("\"CodigoExterno\" IS NOT NULL");
        b.HasOne(p => p.Cliente).WithMany().HasForeignKey(p => p.ClienteId);
    }
}
