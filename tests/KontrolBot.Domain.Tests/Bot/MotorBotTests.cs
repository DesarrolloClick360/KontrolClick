using KontrolBot.Domain.Bot;
using KontrolBot.Domain.Entities.Chatbots;

namespace KontrolBot.Domain.Tests.Bot;

[TestClass]
public sealed class MotorBotTests
{
    private static readonly TimeOnly Mediodia = new(12, 0);

    private static Chatbot Bot()
    {
        var bot = new Chatbot
        {
            MensajeBienvenida = "Bienvenido",
            MensajeNoEntendido = "No entendí",
            MensajeFueraHorario = "Fuera de horario",
            HorarioInicio = new TimeOnly(8, 0),
            HorarioFin = new TimeOnly(17, 0),
        };
        bot.Opciones.Add(new ChatbotOpcion { Id = 10, Orden = 1, Titulo = "Horario", PalabrasClave = "horario,abierto", Respuesta = "De 8 a 17" });
        bot.Opciones.Add(new ChatbotOpcion { Id = 20, Orden = 2, Titulo = "Consultar saldo", PalabrasClave = "saldo,estado de cuenta", EscalaAAgente = true, EquipoDestinoId = 5 });
        bot.Opciones.Add(new ChatbotOpcion { Id = 30, Orden = 3, Titulo = "Inactiva", PalabrasClave = "oculta", Activo = false });
        return bot;
    }

    private static IReadOnlyList<AccionBot> Decidir(string? texto, bool nueva = false, string? id = null, TimeOnly? hora = null) =>
        MotorBot.Decidir(Bot(), new EntradaBot(texto, id, nueva, hora ?? Mediodia));

    [TestMethod]
    public void ConversacionNueva_SinOpcion_MuestraMenuConBienvenida()
    {
        var acciones = Decidir("hola", nueva: true);

        var menu = (MostrarMenu)acciones.Single();
        Assert.AreEqual("Bienvenido", menu.Cuerpo);
        Assert.HasCount(2, menu.Opciones); // la inactiva no aparece
    }

    [TestMethod]
    public void PalabraClave_ConTildesYMayusculas_EncuentraLaOpcion()
    {
        var acciones = Decidir("¿Cuál es el HORARIO?");

        Assert.AreEqual("De 8 a 17", ((ResponderTexto)acciones.Single()).Texto);
    }

    [TestMethod]
    public void PalabraClaveCompuesta_SeReconoce()
    {
        var acciones = Decidir("quiero mi estado de cuenta por favor");

        Assert.IsInstanceOfType<DerivarAAgente>(acciones[^1]);
    }

    [TestMethod]
    public void NumeroDeOpcion_SeleccionaPorPosicion()
    {
        var acciones = Decidir("1");

        Assert.AreEqual("De 8 a 17", ((ResponderTexto)acciones.Single()).Texto);
    }

    [TestMethod]
    public void BotonDelMenu_SeleccionaPorId()
    {
        var acciones = Decidir(null, id: MotorBot.PrefijoOpcion + "20");

        Assert.AreEqual(5, ((DerivarAAgente)acciones[^1]).EquipoId);
    }

    [TestMethod]
    public void Escalar_DentroDeHorario_AvisaDerivacion()
    {
        var acciones = Decidir("saldo");

        Assert.AreEqual(MotorBot.TextoDerivacion, ((ResponderTexto)acciones[0]).Texto);
        Assert.IsInstanceOfType<DerivarAAgente>(acciones[1]);
    }

    [TestMethod]
    public void Escalar_FueraDeHorario_AvisaHorarioYDerivaIgual()
    {
        var acciones = Decidir("saldo", hora: new TimeOnly(20, 0));

        Assert.AreEqual("Fuera de horario", ((ResponderTexto)acciones[0]).Texto);
        Assert.IsInstanceOfType<DerivarAAgente>(acciones[1]);
    }

    [TestMethod]
    public void TextoSinCoincidencia_RespondeNoEntendidoConMenu()
    {
        var acciones = Decidir("quiero comprar un elefante");

        Assert.AreEqual("No entendí", ((MostrarMenu)acciones.Single()).Cuerpo);
    }

    [TestMethod]
    public void OpcionInactiva_NoSeActivaPorPalabraClave()
    {
        var acciones = Decidir("oculta");

        Assert.IsInstanceOfType<MostrarMenu>(acciones.Single());
    }

    [TestMethod]
    public void PalabraMenu_MuestraElMenu()
    {
        var acciones = Decidir("Menú");

        Assert.AreEqual(MotorBot.TextoMenu, ((MostrarMenu)acciones.Single()).Cuerpo);
    }

    [TestMethod]
    [DataRow(7, 59, true)]
    [DataRow(8, 0, false)]
    [DataRow(16, 59, false)]
    [DataRow(17, 0, true)]
    public void FueraDeHorario_RespetaLimites(int horas, int minutos, bool esperado)
    {
        Assert.AreEqual(esperado, MotorBot.FueraDeHorario(Bot(), new TimeOnly(horas, minutos)));
    }

    [TestMethod]
    public void FueraDeHorario_HorarioNocturno_CruzaMedianoche()
    {
        var bot = new Chatbot { HorarioInicio = new TimeOnly(22, 0), HorarioFin = new TimeOnly(6, 0) };

        Assert.IsFalse(MotorBot.FueraDeHorario(bot, new TimeOnly(23, 30)));
        Assert.IsFalse(MotorBot.FueraDeHorario(bot, new TimeOnly(5, 0)));
        Assert.IsTrue(MotorBot.FueraDeHorario(bot, new TimeOnly(12, 0)));
    }
}
