using KontrolBot.Contracts.Enums;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Conversaciones;

namespace KontrolBot.Domain.Tests.Conversaciones;

[TestClass]
public sealed class BandejaTests
{
    private static readonly DateTime Ahora = new(2026, 11, 5, 18, 0, 0, DateTimeKind.Utc);

    private static Conversacion EnEspera() => new()
    {
        Estado = EstadoConversacion.EsperandoAgente,
        EquipoId = 3,
        UltimoMensajeClienteEn = Ahora.AddHours(-1),
        MensajesNoLeidos = 4,
    };

    [TestMethod]
    public void Tomar_EnEspera_QuedaAsignada()
    {
        var conversacion = EnEspera();

        conversacion.Tomar(7);

        Assert.AreEqual(EstadoConversacion.Agente, conversacion.Estado);
        Assert.AreEqual(7, conversacion.AgenteAsignadoId);
    }

    [TestMethod]
    public void Tomar_LaQueAtiendeOtroAgente_Falla()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(7);

        Assert.ThrowsExactly<ReglaNegocioException>(() => conversacion.Tomar(8));
    }

    [TestMethod]
    public void Tomar_LaPropia_EsIdempotente()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(7);

        conversacion.Tomar(7);

        Assert.AreEqual(7, conversacion.AgenteAsignadoId);
    }

    [TestMethod]
    public void TransferirAEquipo_QuedaEnEsperaSinAgente()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(7);

        conversacion.Transferir(null, 9);

        Assert.AreEqual(EstadoConversacion.EsperandoAgente, conversacion.Estado);
        Assert.IsNull(conversacion.AgenteAsignadoId);
        Assert.AreEqual(9, conversacion.EquipoId);
    }

    [TestMethod]
    public void TransferirAAgente_QuedaAsignadaAlNuevo()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(7);

        conversacion.Transferir(8, null);

        Assert.AreEqual(8, conversacion.AgenteAsignadoId);
        Assert.AreEqual(3, conversacion.EquipoId);
    }

    [TestMethod]
    public void Transferir_SinDestino_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(() => EnEspera().Transferir(null, null));
    }

    [TestMethod]
    public void DevolverAlBot_LiberaAlAgente()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(7);

        conversacion.DevolverAlBot();

        Assert.AreEqual(EstadoConversacion.Bot, conversacion.Estado);
        Assert.IsNull(conversacion.AgenteAsignadoId);
    }

    [TestMethod]
    public void Cerrar_RegistraQuienYCuando_YNoSePuedeVolverACerrar()
    {
        var conversacion = EnEspera();

        conversacion.Cerrar(7, Ahora);

        Assert.AreEqual(EstadoConversacion.Cerrada, conversacion.Estado);
        Assert.AreEqual(Ahora, conversacion.CerradaEn);
        Assert.AreEqual(7, conversacion.CerradaPorId);
        Assert.ThrowsExactly<ReglaNegocioException>(() => conversacion.Cerrar(7, Ahora));
        Assert.ThrowsExactly<ReglaNegocioException>(() => conversacion.Tomar(7));
    }

    [TestMethod]
    public void Responder_SinTomarla_Falla()
    {
        Assert.ThrowsExactly<ReglaNegocioException>(() => EnEspera().ValidarRespuestaDeAgente(7, Ahora));
    }

    [TestMethod]
    public void Responder_SiLaAtiendeOtro_Falla()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(8);

        Assert.ThrowsExactly<ReglaNegocioException>(() => conversacion.ValidarRespuestaDeAgente(7, Ahora));
    }

    [TestMethod]
    public void Responder_ConVentanaCerrada_Falla()
    {
        var conversacion = EnEspera();
        conversacion.UltimoMensajeClienteEn = Ahora.AddHours(-25);
        conversacion.Tomar(7);

        Assert.ThrowsExactly<ReglaNegocioException>(() => conversacion.ValidarRespuestaDeAgente(7, Ahora));
    }

    [TestMethod]
    public void Responder_AsignadaYEnVentana_NoFalla()
    {
        var conversacion = EnEspera();
        conversacion.Tomar(7);

        conversacion.ValidarRespuestaDeAgente(7, Ahora);

        Assert.AreEqual(Ahora.AddHours(23), conversacion.VentanaCierraEn);
    }

    [TestMethod]
    public void MarcarLeida_PoneContadorEnCero()
    {
        var conversacion = EnEspera();

        conversacion.MarcarLeida();

        Assert.AreEqual(0, conversacion.MensajesNoLeidos);
    }
}
