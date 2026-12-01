using KontrolBot.Domain.Entities.Empresas;
using KontrolBot.Domain.Entities.Plataforma;
using KontrolBot.Infrastructure.Persistencia.Catalogo.Configuraciones;
using KontrolBot.Infrastructure.Persistencia.Comun;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Persistencia.Catalogo;

/// <summary>Base única de la plataforma: empresas (tenants), usuarios master y enrutamiento de números de WhatsApp.</summary>
public sealed class CatalogoDbContext(DbContextOptions<CatalogoDbContext> opciones) : DbContext(opciones)
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<EnrutamientoNumero> EnrutamientosNumero => Set<EnrutamientoNumero>();
    public DbSet<UsuarioMaster> UsuariosMaster => Set<UsuarioMaster>();
    public DbSet<RefreshTokenMaster> RefreshTokensMaster => Set<RefreshTokenMaster>();
    public DbSet<EventoWebhook> EventosWebhook => Set<EventoWebhook>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        ConvencionesModelo.Aplicar(configurationBuilder);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(CatalogoDbContext).Assembly,
            t => t.Namespace == typeof(EmpresaConfiguracion).Namespace);
        ConvencionesModelo.Finalizar(modelBuilder);
    }
}
