using KontrolBot.Domain.Entities.Auditoria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;

internal sealed class RegistroAuditoriaConfiguracion : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> b)
    {
        b.ToTable("RegistrosAuditoria");
        // Sin FK a Usuarios a propósito: la bitácora sobrevive aunque el usuario cambie o se desactive.
        b.HasIndex(r => r.FechaHoraUtc);
        b.HasIndex(r => new { r.UsuarioId, r.FechaHoraUtc });
    }
}
