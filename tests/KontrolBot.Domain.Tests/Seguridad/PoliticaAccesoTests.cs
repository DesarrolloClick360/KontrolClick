using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Seguridad;

namespace KontrolBot.Domain.Tests.Seguridad;

[TestClass]
public sealed class PoliticaAccesoTests
{
    private static readonly DateTime Ahora = new(2026, 10, 31, 18, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void CuatroFallos_NoBloquean()
    {
        var usuario = new Usuario();
        for (var i = 0; i < PoliticaAcceso.MaximoIntentos - 1; i++)
        {
            PoliticaAcceso.RegistrarFallo(usuario, Ahora);
        }

        Assert.IsFalse(PoliticaAcceso.EstaBloqueada(usuario, Ahora));
        Assert.AreEqual(PoliticaAcceso.MaximoIntentos - 1, usuario.IntentosFallidos);
    }

    [TestMethod]
    public void QuintoFallo_BloqueaQuinceMinutosYReiniciaContador()
    {
        var usuario = new Usuario();
        for (var i = 0; i < PoliticaAcceso.MaximoIntentos; i++)
        {
            PoliticaAcceso.RegistrarFallo(usuario, Ahora);
        }

        Assert.IsTrue(PoliticaAcceso.EstaBloqueada(usuario, Ahora.AddMinutes(14)));
        Assert.IsFalse(PoliticaAcceso.EstaBloqueada(usuario, Ahora.AddMinutes(15)));
        Assert.AreEqual(0, usuario.IntentosFallidos);
    }

    [TestMethod]
    public void Exito_LimpiaBloqueoYRegistraAcceso()
    {
        var usuario = new Usuario { IntentosFallidos = 3, BloqueadoHasta = Ahora.AddMinutes(-1) };

        PoliticaAcceso.RegistrarExito(usuario, Ahora);

        Assert.AreEqual(0, usuario.IntentosFallidos);
        Assert.IsNull(usuario.BloqueadoHasta);
        Assert.AreEqual(Ahora, usuario.UltimoAcceso);
    }

    [TestMethod]
    [DataRow("corta1")]
    [DataRow("solamenteletras")]
    [DataRow("1234567890")]
    public void PasswordDebil_Falla(string password)
    {
        Assert.ThrowsExactly<ReglaNegocioException>(() => PoliticaAcceso.ValidarPasswordNueva(password));
    }

    [TestMethod]
    public void PasswordIgualALaActual_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(() => PoliticaAcceso.ValidarPasswordNueva("Kontrol2026x", "Kontrol2026x"));
    }

    [TestMethod]
    public void PasswordValida_NoFalla()
    {
        PoliticaAcceso.ValidarPasswordNueva("Kontrol2026x", "Anterior2025");
    }
}
