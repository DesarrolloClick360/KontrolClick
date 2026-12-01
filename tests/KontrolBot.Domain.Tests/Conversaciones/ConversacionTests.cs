using KontrolBot.Domain.Entities.Conversaciones;

namespace KontrolBot.Domain.Tests.Conversaciones;

[TestClass]
public sealed class ConversacionTests
{
    private static readonly DateTime Ahora = new(2026, 10, 21, 12, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void VentanaAbierta_SinMensajeDelCliente_EsFalsa()
    {
        var conversacion = new Conversacion();

        Assert.IsFalse(conversacion.VentanaAbierta(Ahora));
    }

    [TestMethod]
    public void VentanaAbierta_MensajeHaceMenosDe24Horas_EsVerdadera()
    {
        var conversacion = new Conversacion { UltimoMensajeClienteEn = Ahora.AddHours(-23) };

        Assert.IsTrue(conversacion.VentanaAbierta(Ahora));
    }

    [TestMethod]
    public void VentanaAbierta_MensajeHaceMasDe24Horas_EsFalsa()
    {
        var conversacion = new Conversacion { UltimoMensajeClienteEn = Ahora.AddHours(-25) };

        Assert.IsFalse(conversacion.VentanaAbierta(Ahora));
    }

    [TestMethod]
    public void VentanaAbierta_ExactamenteA24Horas_EstaCerrada()
    {
        var conversacion = new Conversacion { UltimoMensajeClienteEn = Ahora.AddHours(-24) };

        Assert.IsFalse(conversacion.VentanaAbierta(Ahora));
    }
}
