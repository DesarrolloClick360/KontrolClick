using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KontrolBot.Infrastructure.Persistencia;

// Solo para "dotnet ef migrations add": crear una migración no se conecta a la base.
// Para "dotnet ef database update" usar KONTROLBOT_DISENO_CONN; la contraseña puede ir en la variable PGPASSWORD.

public sealed class CatalogoFabricaDiseno : IDesignTimeDbContextFactory<CatalogoDbContext>
{
    public CatalogoDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<CatalogoDbContext>().UseNpgsql(CadenaDiseno.Para("kontrolbot_catalogo")).Options);
}

public sealed class EmpresaFabricaDiseno : IDesignTimeDbContextFactory<EmpresaDbContext>
{
    public EmpresaDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<EmpresaDbContext>().UseNpgsql(CadenaDiseno.Para("kontrolbot_diseno")).Options);
}

internal static class CadenaDiseno
{
    public static string Para(string baseDatos) =>
        Environment.GetEnvironmentVariable("KONTROLBOT_DISENO_CONN")
        ?? $"Host=localhost;Port=5432;Database={baseDatos};Username=postgres";
}
