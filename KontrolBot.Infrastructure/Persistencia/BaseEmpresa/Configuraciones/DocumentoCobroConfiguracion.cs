using KontrolBot.Domain.Entities.Cartera;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

/// <summary>Version (uint + [Timestamp]) la mapea Npgsql a la columna de sistema xmin.</summary>
internal sealed class DocumentoCobroConfiguracion : IEntityTypeConfiguration<DocumentoCobro>
{
    public void Configure(EntityTypeBuilder<DocumentoCobro> b)
    {
        b.ToTable("DocumentosCobro", t =>
        {
            // Segunda línea de defensa: aunque alguien escriba directo en la base, el saldo no puede quedar inconsistente.
            t.HasCheckConstraint("CK_DocumentosCobro_Monto", "\"MontoOriginal\" > 0");
            t.HasCheckConstraint("CK_DocumentosCobro_Saldo", "\"Saldo\" >= 0 AND \"Saldo\" <= \"MontoOriginal\"");
            t.HasCheckConstraint("CK_DocumentosCobro_Fechas", "\"FechaVencimiento\" >= \"FechaEmision\"");
        });
        // Serie puede ser nula: NULLS NOT DISTINCT evita dos "F-001" sin serie para el mismo cliente.
        b.HasIndex(d => new { d.ClienteId, d.Tipo, d.Serie, d.Numero }).IsUnique().AreNullsDistinct(false);
        b.HasIndex(d => new { d.Estado, d.FechaVencimiento });
        b.HasIndex(d => d.CodigoExterno).IsUnique().HasFilter("\"CodigoExterno\" IS NOT NULL");
        b.HasOne(d => d.Cliente).WithMany().HasForeignKey(d => d.ClienteId);
    }
}
