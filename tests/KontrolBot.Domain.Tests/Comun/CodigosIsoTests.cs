using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Tests.Comun;

[TestClass]
public sealed class CodigosIsoTests
{
    [TestMethod]
    [DataRow("+50238668076", "GT")]
    [DataRow("+50766554433", "PA")]
    [DataRow("+50377889900", "SV")]
    [DataRow("50766554433", "PA")]
    [DataRow("+525512345678", "MX")]
    public void PaisPorTelefono_ReconocePrefijo(string telefono, string esperado)
    {
        Assert.AreEqual(esperado, CodigosIso.PaisPorTelefono(telefono));
    }

    [TestMethod]
    [DataRow("+15551503167")]
    [DataRow("+999123456")]
    [DataRow("")]
    public void PaisPorTelefono_SinCertezaDevuelveNulo(string telefono)
    {
        Assert.IsNull(CodigosIso.PaisPorTelefono(telefono));
    }

    [TestMethod]
    public void NormalizarMoneda_PasaAMayusculas()
    {
        Assert.AreEqual("USD", CodigosIso.NormalizarMoneda(" usd "));
    }
}
