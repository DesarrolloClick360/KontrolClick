using KontrolBot.Application.Mensajeria;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KontrolBot.Api.Controllers;

/// <summary>
/// URL única que Meta llama para todos los números de todas las empresas.
/// Anónimo a propósito (Meta no manda JWT): la seguridad es la firma HMAC con el App Secret.
/// </summary>
[ApiController]
[Route("api/webhooks/whatsapp")]
[AllowAnonymous]
public sealed class WebhookWhatsAppController(IReceptorWebhooks receptor) : ControllerBase
{
    private const int TamanoMaximo = 1024 * 1024;

    /// <summary>Meta verifica la URL una sola vez al configurarla.</summary>
    [HttpGet]
    public IActionResult Verificar(
        [FromQuery(Name = "hub.mode")] string? modo,
        [FromQuery(Name = "hub.verify_token")] string? token,
        [FromQuery(Name = "hub.challenge")] string? desafio) =>
        receptor.VerificarSuscripcion(modo, token, desafio) is { } respuesta
            ? Content(respuesta, "text/plain")
            : StatusCode(StatusCodes.Status403Forbidden);

    [HttpPost]
    [RequestSizeLimit(TamanoMaximo)]
    public async Task<IActionResult> Recibir(CancellationToken ct)
    {
        // Se lee el cuerpo crudo: la firma se calcula sobre los bytes exactos que mandó Meta.
        using var memoria = new MemoryStream();
        await Request.Body.CopyToAsync(memoria, ct);
        var firma = Request.Headers["X-Hub-Signature-256"].ToString();

        return await receptor.RecibirAsync(memoria.ToArray(), firma, ct) ? Ok() : Unauthorized();
    }
}
