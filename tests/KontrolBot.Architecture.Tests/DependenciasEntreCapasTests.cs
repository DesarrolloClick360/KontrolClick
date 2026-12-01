using System.Reflection;
using System.Text.RegularExpressions;

namespace KontrolBot.Architecture.Tests;

/// <summary>
/// Reglas de dependencia entre proyectos. Solo se validan prohibiciones: el compilador omite las
/// referencias que no se usan en código, por lo que una referencia "esperada" no siempre aparece.
/// </summary>
[TestClass]
public sealed class DependenciasEntreCapasTests
{
    private static List<string> ReferenciasInternas(string ensamblado) =>
        Assembly.Load(ensamblado)
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty)
            .Where(n => n.StartsWith("KontrolBot.", StringComparison.Ordinal))
            .ToList();

    private static void NoDebeReferenciar(string ensamblado, params string[] prohibidos)
    {
        var infracciones = ReferenciasInternas(ensamblado).Intersect(prohibidos).ToList();

        Assert.IsEmpty(
            infracciones,
            $"{ensamblado} no debe referenciar a: {string.Join(", ", infracciones)}");
    }

    private static string RaizSolucion()
    {
        var directorio = new DirectoryInfo(AppContext.BaseDirectory);
        while (directorio is not null && !File.Exists(Path.Combine(directorio.FullName, "KontrolBot.slnx")))
        {
            directorio = directorio.Parent;
        }

        return directorio?.FullName
            ?? throw new InvalidOperationException("No se encontró KontrolBot.slnx subiendo desde el directorio de pruebas.");
    }

    [TestMethod]
    public void Contracts_NoDependeDeNingunProyectoInterno()
    {
        var referencias = ReferenciasInternas("KontrolBot.Contracts");

        Assert.IsEmpty(referencias, $"Contracts referencia: {string.Join(", ", referencias)}");
    }

    [TestMethod]
    public void Domain_SoloDependeDeContracts()
    {
        NoDebeReferenciar(
            "KontrolBot.Domain",
            "KontrolBot.Application", "KontrolBot.Infrastructure", "KontrolBot.Api", "KontrolBot.Client");
    }

    [TestMethod]
    public void Application_NoDependeDeInfrastructureNiApiNiClient()
    {
        NoDebeReferenciar("KontrolBot.Application", "KontrolBot.Infrastructure", "KontrolBot.Api", "KontrolBot.Client");
    }

    [TestMethod]
    public void Infrastructure_NoDependeDeApiNiClient()
    {
        NoDebeReferenciar("KontrolBot.Infrastructure", "KontrolBot.Api", "KontrolBot.Client");
    }

    [TestMethod]
    public void Api_NoDependeDelClient()
    {
        NoDebeReferenciar("KontrolBot.Api", "KontrolBot.Client");
    }

    [TestMethod]
    public void Client_SoloReferenciaAContracts()
    {
        var ruta = Path.Combine(RaizSolucion(), "src", "KontrolBot.Client", "KontrolBot.Client.csproj");
        var referencias = Regex
            .Matches(File.ReadAllText(ruta), "ProjectReference\\s+Include=\"([^\"]+)\"")
            .Select(m => Path.GetFileNameWithoutExtension(m.Groups[1].Value.Replace('\\', '/')))
            .ToList();

        CollectionAssert.AreEqual(new[] { "KontrolBot.Contracts" }, referencias);
    }
}
