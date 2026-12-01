using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Domain.Entities.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class GestionCobroConfiguracion : IEntityTypeConfiguration<GestionCobro>
{
    public void Configure(EntityTypeBuilder<GestionCobro> b)
    {
        b.ToTable("GestionesCobro");
        b.HasIndex(g => new { g.ClienteId, g.CreadoEn });
        b.HasOne<Cliente>().WithMany().HasForeignKey(g => g.ClienteId);
        b.HasOne<DocumentoCobro>().WithMany().HasForeignKey(g => g.DocumentoCobroId);
        b.HasOne<Conversacion>().WithMany().HasForeignKey(g => g.ConversacionId);
        b.HasOne<PromesaPago>().WithMany().HasForeignKey(g => g.PromesaPagoId);
        b.HasOne<Usuario>().WithMany().HasForeignKey(g => g.UsuarioId);
    }
}
