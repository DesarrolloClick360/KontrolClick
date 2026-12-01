namespace KontrolBot.Application.Mensajeria;

/// <summary>Puerta de entrada de los webhooks de WhatsApp (Meta Cloud API).</summary>
public interface IReceptorWebhooks
{
    /// <summary>Verificación de suscripción de Meta (GET). Devuelve el challenge si el token coincide; si no, null.</summary>
    string? VerificarSuscripcion(string? modo, string? tokenVerificacion, string? desafio);

    /// <summary>
    /// Valida la firma X-Hub-Signature-256 con el App Secret y deja el evento en la bandeja para procesarlo aparte.
    /// false = firma inválida (no viene de Meta).
    /// </summary>
    Task<bool> RecibirAsync(byte[] cuerpo, string? firma, CancellationToken ct);
}
