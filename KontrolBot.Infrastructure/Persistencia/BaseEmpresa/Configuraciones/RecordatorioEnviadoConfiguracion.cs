using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Conversaciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class RecordatorioEnviadoConfiguracion : IEntityTypeConfiguration<RecordatorioEnviado>
{
    public void Configure(EntityTypeBuilder<RecordatorioEnviado> b)
    {
        b.ToTable("RecordatoriosEnviados");
        // Si el proceso diario corre dos veces, el segundo intento choca aquí y no se reenvía.
        b.HasIndex(r => new { r.DocumentoCobroId, r.PasoRecordatorioId }).IsUnique();
        b.HasOne<DocumentoCobro>().WithMany().HasForeignKey(r => r.DocumentoCobroId);
        b.HasOne<PasoRecordatorio>().WithMany().HasForeignKey(r => r.PasoRecordatorioId);
        b.HasOne<Mensaje>().WithMany().HasForeignKey(r => r.MensajeId);
    }
}
