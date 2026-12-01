using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using KontrolBot.Domain.Bot;
using KontrolBot.Domain.Entities.Chatbots;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure.WhatsApp;

internal sealed record CanalEnvio(string PhoneNumberId, string AccessToken, string ApiVersion);

/// <summary>A quién se envía: por número si lo conocemos; si no, por BSUID (campo "recipient").</summary>
internal sealed record DestinoWhatsApp(string? Telefono, string? Bsuid);

internal sealed record ResultadoEnvio(bool Exito, string? ExternalId, string? Error);

/// <summary>Envío de mensajes por la Graph API de Meta.</summary>
internal sealed class ClienteWhatsApp(HttpClient http, ILogger<ClienteWhatsApp> log)
{
    private const int MaxBotones = 3;
    private const int MaxFilasLista = 10;

    public Task<ResultadoEnvio> EnviarTextoAsync(CanalEnvio canal, DestinoWhatsApp destino, string texto, CancellationToken ct) =>
        EnviarAsync(canal, destino, new Dictionary<string, object?>
        {
            ["type"] = "text",
            ["text"] = new { preview_url = false, body = Recortar(texto, 4096) },
        }, ct);

    /// <summary>Hasta 3 opciones como botones; más, como lista (máximo 10).</summary>
    public Task<ResultadoEnvio> EnviarMenuAsync(
        CanalEnvio canal, DestinoWhatsApp destino, string cuerpo, IReadOnlyList<ChatbotOpcion> opciones, CancellationToken ct)
    {
        object interactivo = opciones.Count <= MaxBotones
            ? new
            {
                type = "button",
                body = new { text = Recortar(cuerpo, 1024) },
                action = new
                {
                    buttons = opciones.Select(o => new
                    {
                        type = "reply",
                        reply = new { id = MotorBot.PrefijoOpcion + o.Id, title = Recortar(o.Titulo, 20) },
                    }),
                },
            }
            : new
            {
                type = "list",
                body = new { text = Recortar(cuerpo, 1024) },
                action = new
                {
                    button = "Ver opciones",
                    sections = new[]
                    {
                        new
                        {
                            title = "Opciones",
                            rows = opciones.Take(MaxFilasLista).Select(o => new
                            {
                                id = MotorBot.PrefijoOpcion + o.Id,
                                title = Recortar(o.Titulo, 24),
                            }),
                        },
                    },
                },
            };

        return EnviarAsync(canal, destino, new Dictionary<string, object?> { ["type"] = "interactive", ["interactive"] = interactivo }, ct);
    }

    private async Task<ResultadoEnvio> EnviarAsync(
        CanalEnvio canal, DestinoWhatsApp destino, Dictionary<string, object?> cuerpo, CancellationToken ct)
    {
        cuerpo["messaging_product"] = "whatsapp";
        cuerpo["recipient_type"] = "individual";
        if (!string.IsNullOrWhiteSpace(destino.Telefono))
        {
            cuerpo["to"] = destino.Telefono.TrimStart('+');
        }
        else if (!string.IsNullOrWhiteSpace(destino.Bsuid))
        {
            cuerpo["recipient"] = destino.Bsuid;
        }
        else
        {
            return new ResultadoEnvio(false, null, "El cliente no tiene número ni BSUID.");
        }

        using var solicitud = new HttpRequestMessage(HttpMethod.Post, $"{canal.ApiVersion}/{canal.PhoneNumberId}/messages")
        {
            Content = JsonContent.Create(cuerpo),
        };
        solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", canal.AccessToken);

        try
        {
            using var respuesta = await http.SendAsync(solicitud, ct);
            var json = await respuesta.Content.ReadAsStringAsync(ct);
            using var documento = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
            var raiz = documento.RootElement;

            if (respuesta.IsSuccessStatusCode
                && raiz.TryGetProperty("messages", out var mensajes)
                && mensajes.GetArrayLength() > 0
                && mensajes[0].TryGetProperty("id", out var id))
            {
                return new ResultadoEnvio(true, id.GetString(), null);
            }

            var error = raiz.TryGetProperty("error", out var e) && e.TryGetProperty("message", out var m)
                ? $"{(int)respuesta.StatusCode}: {m.GetString()}"
                : $"{(int)respuesta.StatusCode}: {Recortar(json, 300)}";
            log.LogWarning("Meta rechazó el envío por {PhoneNumberId}: {Error}", canal.PhoneNumberId, error);
            return new ResultadoEnvio(false, null, error);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            log.LogWarning(ex, "No se pudo enviar el mensaje por {PhoneNumberId}.", canal.PhoneNumberId);
            return new ResultadoEnvio(false, null, ex.Message);
        }
    }

    private static string Recortar(string texto, int largo) => texto.Length <= largo ? texto : texto[..largo];
}
