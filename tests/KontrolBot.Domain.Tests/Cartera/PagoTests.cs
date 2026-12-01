using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Comun;

namespace KontrolBot.Domain.Tests.Cartera;

[TestClass]
public sealed class PagoTests
{
    private static readonly DateOnly Hoy = new(2026, 10, 31);
    private static readonly DateTime AhoraUtc = new(2026, 10, 31, 18, 0, 0, DateTimeKind.Utc);

    private static DocumentoCobro Documento(string numero, int diasVencimiento, decimal monto, string moneda = "USD", int clienteId = 1) =>
        DocumentoCobro.Registrar(clienteId, numero, Hoy.AddDays(-60), Hoy.AddDays(diasVencimiento), moneda, monto);

    private static Pago NuevoPago(decimal monto, string moneda = "USD") =>
        Pago.Registrar(1, Hoy, moneda, monto, MetodoPago.Transferencia, "TRX-123");

    [TestMethod]
    public void AplicarA_AbonoParcial_DejaDocumentoParcial()
    {
        var documento = Documento("F-1", -10, 500m);
        var pago = NuevoPago(200m);

        pago.AplicarA(documento, 200m, AhoraUtc);

        Assert.AreEqual(300m, documento.Saldo);
        Assert.AreEqual(EstadoDocumentoCobro.Parcial, documento.Estado);
        Assert.AreEqual(0m, pago.SaldoAFavor);
    }

    [TestMethod]
    public void AplicarA_MasQueElSaldoDelDocumento_Falla()
    {
        var documento = Documento("F-1", -10, 100m);

        Assert.ThrowsExactly<ReglaNegocioException>(() => NuevoPago(300m).AplicarA(documento, 150m, AhoraUtc));
    }

    [TestMethod]
    public void AplicarA_MasQueLoDisponibleDelPago_Falla()
    {
        var documento = Documento("F-1", -10, 500m);

        Assert.ThrowsExactly<ReglaNegocioException>(() => NuevoPago(100m).AplicarA(documento, 150m, AhoraUtc));
    }

    [TestMethod]
    public void AplicarA_OtraMoneda_Falla()
    {
        var documento = Documento("F-1", -10, 500m, moneda: "GTQ");

        Assert.ThrowsExactly<ReglaNegocioException>(() => NuevoPago(100m).AplicarA(documento, 100m, AhoraUtc));
    }

    [TestMethod]
    public void AplicarA_OtroCliente_Falla()
    {
        var documento = Documento("F-1", -10, 500m, clienteId: 2);

        Assert.ThrowsExactly<ReglaNegocioException>(() => NuevoPago(100m).AplicarA(documento, 100m, AhoraUtc));
    }

    [TestMethod]
    public void AplicarAutomaticamente_CubreLoMasAtrasadoPrimeroYDejaSaldoAFavor()
    {
        var reciente = Documento("F-3", 5, 300m);
        var masAtrasado = Documento("F-1", -40, 200m);
        var atrasado = Documento("F-2", -10, 400m);
        var enQuetzales = Documento("F-4", -50, 100m, moneda: "GTQ");
        var pago = NuevoPago(1000m);

        var aplicadas = pago.AplicarAutomaticamente([reciente, masAtrasado, atrasado, enQuetzales], AhoraUtc);

        Assert.HasCount(3, aplicadas);
        Assert.AreEqual(EstadoDocumentoCobro.Pagado, masAtrasado.Estado);
        Assert.AreEqual(EstadoDocumentoCobro.Pagado, atrasado.Estado);
        Assert.AreEqual(EstadoDocumentoCobro.Pagado, reciente.Estado);
        Assert.AreEqual(EstadoDocumentoCobro.Pendiente, enQuetzales.Estado);
        Assert.AreEqual(100m, pago.SaldoAFavor);
    }

    [TestMethod]
    public void AplicarAutomaticamente_PagoInsuficiente_AbonaParcialAlUltimo()
    {
        var masAtrasado = Documento("F-1", -40, 200m);
        var atrasado = Documento("F-2", -10, 400m);
        var pago = NuevoPago(350m);

        pago.AplicarAutomaticamente([atrasado, masAtrasado], AhoraUtc);

        Assert.AreEqual(EstadoDocumentoCobro.Pagado, masAtrasado.Estado);
        Assert.AreEqual(250m, atrasado.Saldo);
        Assert.AreEqual(0m, pago.SaldoAFavor);
    }

    [TestMethod]
    public void Anular_DevuelveElSaldoALosDocumentos()
    {
        var uno = Documento("F-1", -40, 200m);
        var dos = Documento("F-2", -10, 400m);
        var pago = NuevoPago(350m);
        pago.AplicarAutomaticamente([uno, dos], AhoraUtc);

        pago.Anular("Transferencia rechazada por el banco", 7, AhoraUtc);

        Assert.AreEqual(EstadoPago.Anulado, pago.Estado);
        Assert.AreEqual(200m, uno.Saldo);
        Assert.AreEqual(EstadoDocumentoCobro.Pendiente, uno.Estado);
        Assert.AreEqual(400m, dos.Saldo);
        Assert.AreEqual(0m, pago.SaldoAFavor);
    }

    [TestMethod]
    public void Anular_DosVeces_Falla()
    {
        var pago = NuevoPago(100m);
        pago.Anular("Duplicado", 7, AhoraUtc);

        Assert.ThrowsExactly<ReglaNegocioException>(() => pago.Anular("Duplicado", 7, AhoraUtc));
    }

    [TestMethod]
    public void PagoAnulado_NoSePuedeAplicar()
    {
        var pago = NuevoPago(100m);
        pago.Anular("Duplicado", 7, AhoraUtc);

        Assert.ThrowsExactly<ReglaNegocioException>(() => pago.AplicarA(Documento("F-1", -10, 100m), 50m, AhoraUtc));
    }
}
