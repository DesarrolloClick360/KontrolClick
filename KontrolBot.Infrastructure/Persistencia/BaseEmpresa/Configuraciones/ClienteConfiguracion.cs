using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        // Con nombres de usuario de WhatsApp puede faltar el número o el BSUID, pero nunca los dos.
        b.ToTable("Clientes", t => t.HasCheckConstraint(
            "CK_Clientes_IdentificacionWhatsApp", "\"Telefono\" IS NOT NULL OR \"IdentificadorWhatsApp\" IS NOT NULL"));
        b.HasIndex(c => c.Telefono).IsUnique().HasFilter("\"Telefono\" IS NOT NULL");
        b.HasIndex(c => c.IdentificadorWhatsApp).IsUnique().HasFilter("\"IdentificadorWhatsApp\" IS NOT NULL");
        b.HasIndex(c => c.CodigoExterno).IsUnique().HasFilter("\"CodigoExterno\" IS NOT NULL");
        b.HasIndex(c => c.Pais);
        b.HasOne<PoliticaRecordatorio>().WithMany().HasForeignKey(c => c.PoliticaRecordatorioId);
    }
}
