using KontrolBot.Domain.Entities.Cartera;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class PagoAplicacionConfiguracion : IEntityTypeConfiguration<PagoAplicacion>
{
    public void Configure(EntityTypeBuilder<PagoAplicacion> b)
    {
        b.ToTable("PagosAplicaciones", t => t.HasCheckConstraint("CK_PagosAplicaciones_Monto", "\"Monto\" > 0"));
        b.HasOne(a => a.Pago).WithMany(p => p.Aplicaciones).HasForeignKey(a => a.PagoId);
        b.HasOne(a => a.DocumentoCobro).WithMany(d => d.Aplicaciones).HasForeignKey(a => a.DocumentoCobroId);
    }
}
