using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Conversaciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class PromesaPagoConfiguracion : IEntityTypeConfiguration<PromesaPago>
{
    public void Configure(EntityTypeBuilder<PromesaPago> b)
    {
        b.ToTable("PromesasPago", t => t.HasCheckConstraint("CK_PromesasPago_Monto", "\"Monto\" > 0"));
        b.HasIndex(p => new { p.Estado, p.FechaCompromiso });
        b.HasIndex(p => p.ClienteId);
        b.HasOne<Cliente>().WithMany().HasForeignKey(p => p.ClienteId);
        b.HasOne(p => p.DocumentoCobro).WithMany().HasForeignKey(p => p.DocumentoCobroId);
        b.HasOne<Conversacion>().WithMany().HasForeignKey(p => p.ConversacionId);
    }
}
