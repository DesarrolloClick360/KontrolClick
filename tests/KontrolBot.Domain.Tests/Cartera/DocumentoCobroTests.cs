using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Tests.Cartera;

[TestClass]
public sealed class DocumentoCobroTests
{
    private static readonly DateOnly Vencimiento = new(2026, 10, 31);
    private static readonly DateTime AhoraUtc = new(2026, 10, 31, 18, 0, 0, DateTimeKind.Utc);

    private static DocumentoCobro Documento(decimal monto = 1000m) =>
        DocumentoCobro.Registrar(1, "F-001", Vencimiento.AddDays(-30), Vencimiento, "usd", monto);

    [TestMethod]
    public void Registrar_DejaSaldoIgualAlMontoYMonedaNormalizada()
    {
        var documento = Documento();

        Assert.AreEqual(1000m, documento.Saldo);
        Assert.AreEqual("USD", documento.Moneda);
        Assert.AreEqual(EstadoDocumentoCobro.Pendiente, documento.Estado);
    }

    [TestMethod]
    public void Registrar_MontoConTresDecimales_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(() => Documento(10.005m));
    }

    [TestMethod]
    public void Registrar_VencimientoAntesDeEmision_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(
            () => DocumentoCobro.Registrar(1, "F-001", Vencimiento, Vencimiento.AddDays(-1), "USD", 100m));
    }

    [TestMethod]
    public void Registrar_MonedaInvalida_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(
            () => DocumentoCobro.Registrar(1, "F-001", Vencimiento, Vencimiento, "US", 100m));
    }

    [TestMethod]
    public void ElDiaDelVencimiento_NoEstaVencido()
    {
        var documento = Documento();

        Assert.IsFalse(documento.EstaVencido(Vencimiento));
        Assert.AreEqual(0, documento.DiasRespectoVencimiento(Vencimiento));
    }

    [TestMethod]
    public void DiaSiguienteAlVencimiento_EstaVencidoUnDia()
    {
        var documento = Documento();

        Assert.IsTrue(documento.EstaVencido(Vencimiento.AddDays(1)));
        Assert.AreEqual(1, documento.DiasVencido(Vencimiento.AddDays(1)));
    }

    [TestMethod]
    public void DiasRespectoVencimiento_AntesDelVencimiento_EsNegativo()
    {
        Assert.AreEqual(-3, Documento().DiasRespectoVencimiento(Vencimiento.AddDays(-3)));
    }

    [TestMethod]
    [DataRow(-5, RangoAntiguedad.AlDia)]
    [DataRow(1, RangoAntiguedad.De1a30)]
    [DataRow(30, RangoAntiguedad.De1a30)]
    [DataRow(31, RangoAntiguedad.De31a60)]
    [DataRow(90, RangoAntiguedad.De61a90)]
    [DataRow(91, RangoAntiguedad.MasDe90)]
    public void Antiguedad_UbicaElTramoCorrecto(int diasDespues, RangoAntiguedad esperado)
    {
        Assert.AreEqual(esperado, Documento().Antiguedad(Vencimiento.AddDays(diasDespues)));
    }

    [TestMethod]
    public void DocumentoPagado_NoSeConsideraVencido()
    {
        var documento = Documento(100m);
        var pago = Pago.Registrar(1, Vencimiento, "USD", 100m, MetodoPago.Transferencia);
        pago.AplicarA(documento, 100m, AhoraUtc);

        Assert.AreEqual(EstadoDocumentoCobro.Pagado, documento.Estado);
        Assert.IsFalse(documento.EstaVencido(Vencimiento.AddDays(60)));
    }

    [TestMethod]
    public void Anular_SinAbonos_DejaSaldoEnCero()
    {
        var documento = Documento();

        documento.Anular("Emitido por error", 7, AhoraUtc);

        Assert.AreEqual(EstadoDocumentoCobro.Anulado, documento.Estado);
        Assert.AreEqual(0m, documento.Saldo);
        Assert.AreEqual(7, documento.AnuladoPorId);
    }

    [TestMethod]
    public void Anular_ConAbonos_Falla()
    {
        var documento = Documento();
        Pago.Registrar(1, Vencimiento, "USD", 100m, MetodoPago.Efectivo).AplicarA(documento, 100m, AhoraUtc);

        Assert.ThrowsExactly<ReglaNegocioException>(() => documento.Anular("Error", 7, AhoraUtc));
    }

    [TestMethod]
    public void Anular_SinMotivo_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(() => Documento().Anular(" ", 7, AhoraUtc));
    }
}
