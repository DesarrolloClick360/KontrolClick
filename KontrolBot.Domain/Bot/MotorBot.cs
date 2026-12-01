using System.Globalization;
using System.Text;
using KontrolBot.Domain.Entities.Chatbots;

namespace KontrolBot.Domain.Bot;

/// <summary>Lo que el cliente escribió o eligió, ya interpretado.</summary>
public sealed record EntradaBot(string? Texto, string? IdInteractivo, bool ConversacionNueva, TimeOnly HoraLocal);

public abstract record AccionBot;

public sealed record ResponderTexto(string Texto) : AccionBot;

/// <summary>Menú con las opciones del bot (botones si son hasta 3, lista si son más).</summary>
public sealed record MostrarMenu(string Cuerpo, IReadOnlyList<ChatbotOpcion> Opciones) : AccionBot;

public sealed record DerivarAAgente(int? EquipoId) : AccionBot;

/// <summary>
/// Decide qué responde el bot (sin IA, por menú y palabras clave). Lógica pura: no toca base ni red,
/// por eso se prueba completa con tests.
/// </summary>
public static class MotorBot
{
    /// <summary>Prefijo del id de los botones/filas del menú: "opcion:{Id}".</summary>
    public const string PrefijoOpcion = "opcion:";
    public const string TextoMenu = "Elegí una de estas opciones:";
    public const string TextoDerivacion = "Te estamos comunicando con un asesor. En breve te atiende.";

    private static readonly string[] PalabrasMenu =
        ["menu", "inicio", "opciones", "hola", "buenas", "buenos dias", "buenas tardes", "buenas noches", "volver"];

    public static IReadOnlyList<AccionBot> Decidir(Chatbot bot, EntradaBot entrada)
    {
        var opciones = bot.Opciones.Where(o => o.Activo).OrderBy(o => o.Orden).ThenBy(o => o.Id).ToList();

        var opcion = BuscarOpcion(opciones, entrada);
        if (opcion is not null)
        {
            return AccionesDeOpcion(bot, opcion, opciones, entrada.HoraLocal);
        }

        if (entrada.ConversacionNueva)
        {
            return [Menu(bot.MensajeBienvenida, opciones)];
        }

        if (EsPalabraDeMenu(entrada.Texto))
        {
            return [Menu(TextoMenu, opciones)];
        }

        return [Menu(bot.MensajeNoEntendido, opciones)];
    }

    public static bool FueraDeHorario(Chatbot bot, TimeOnly hora)
    {
        if (bot.HorarioInicio is not { } inicio || bot.HorarioFin is not { } fin || inicio == fin)
        {
            return false;
        }

        // Soporta horarios que cruzan medianoche (ej. 22:00 a 06:00).
        var dentro = inicio < fin ? hora >= inicio && hora < fin : hora >= inicio || hora < fin;
        return !dentro;
    }

    private static List<AccionBot> AccionesDeOpcion(Chatbot bot, ChatbotOpcion opcion, List<ChatbotOpcion> opciones, TimeOnly hora)
    {
        var acciones = new List<AccionBot>();
        if (!string.IsNullOrWhiteSpace(opcion.Respuesta))
        {
            acciones.Add(new ResponderTexto(opcion.Respuesta));
        }

        if (opcion.EscalaAAgente)
        {
            var aviso = FueraDeHorario(bot, hora) && !string.IsNullOrWhiteSpace(bot.MensajeFueraHorario)
                ? bot.MensajeFueraHorario
                : TextoDerivacion;
            acciones.Add(new ResponderTexto(aviso));
            acciones.Add(new DerivarAAgente(opcion.EquipoDestinoId));
        }
        else if (acciones.Count == 0)
        {
            acciones.Add(Menu(TextoMenu, opciones));
        }

        return acciones;
    }

    private static AccionBot Menu(string cuerpo, List<ChatbotOpcion> opciones) =>
        opciones.Count > 0 ? new MostrarMenu(cuerpo, opciones) : new ResponderTexto(cuerpo);

    /// <summary>Por botón del menú, por número ("2") o por palabra clave / título dentro del texto.</summary>
    private static ChatbotOpcion? BuscarOpcion(List<ChatbotOpcion> opciones, EntradaBot entrada)
    {
        if (entrada.IdInteractivo is { } id
            && id.StartsWith(PrefijoOpcion, StringComparison.Ordinal)
            && int.TryParse(id.AsSpan(PrefijoOpcion.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var opcionId))
        {
            return opciones.FirstOrDefault(o => o.Id == opcionId);
        }

        var texto = Normalizar(entrada.Texto);
        if (texto.Length == 0)
        {
            return null;
        }

        if (int.TryParse(texto, NumberStyles.None, CultureInfo.InvariantCulture, out var numero) && numero >= 1 && numero <= opciones.Count)
        {
            return opciones[numero - 1];
        }

        var conEspacios = $" {texto} ";
        return opciones.FirstOrDefault(o =>
            Normalizar(o.Titulo) == texto
            || (o.PalabrasClave ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(Normalizar)
                .Any(p => p.Length > 0 && conEspacios.Contains($" {p} ", StringComparison.Ordinal)));
    }

    private static bool EsPalabraDeMenu(string? texto)
    {
        var normalizado = Normalizar(texto);
        return PalabrasMenu.Any(p => normalizado == p || normalizado.StartsWith(p + " ", StringComparison.Ordinal));
    }

    /// <summary>Minúsculas, sin tildes y sin signos: "¡Hola, Menú!" → "hola menu".</summary>
    public static string Normalizar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return string.Empty;
        }

        var sb = new StringBuilder(texto.Length);
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
        {
            var categoria = CharUnicodeInfo.GetUnicodeCategory(c);
            if (categoria == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            sb.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
        }

        return string.Join(' ', sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
