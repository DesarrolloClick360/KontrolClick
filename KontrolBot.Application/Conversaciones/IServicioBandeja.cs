using KontrolBot.Contracts.Conversaciones;

namespace KontrolBot.Application.Conversaciones;

/// <summary>Bandeja de los agentes: ver conversaciones, tomarlas, responder por WhatsApp, transferir y cerrar.</summary>
public interface IServicioBandeja
{
    Task<IReadOnlyList<ConversacionResumenDto>> ListarAsync(FiltroBandeja filtro, CancellationToken ct);

    Task<ConversacionResumenDto?> ObtenerAsync(int id, CancellationToken ct);

    /// <summary>Página de mensajes, del más viejo al más nuevo. Con antesDeId se piden los anteriores (scroll hacia arriba).</summary>
    Task<IReadOnlyList<MensajeDto>?> MensajesAsync(int id, long? antesDeId, int cantidad, CancellationToken ct);

    Task<bool> MarcarLeidaAsync(int id, CancellationToken ct);

    Task<ConversacionResumenDto?> TomarAsync(int id, CancellationToken ct);

    /// <summary>Toma la conversación en espera más antigua de los equipos del agente. Null si no hay ninguna.</summary>
    Task<ConversacionResumenDto?> TomarSiguienteAsync(CancellationToken ct);

    /// <summary>Envía por WhatsApp. Si Meta lo rechaza, el mensaje queda guardado como fallido con el motivo.</summary>
    Task<MensajeDto?> ResponderAsync(int id, EnviarMensajeSolicitud solicitud, CancellationToken ct);

    Task<ConversacionResumenDto?> TransferirAsync(int id, TransferirSolicitud solicitud, CancellationToken ct);

    Task<ConversacionResumenDto?> DevolverAlBotAsync(int id, CancellationToken ct);

    Task<ConversacionResumenDto?> CerrarAsync(int id, CancellationToken ct);

    /// <summary>Disponibilidad del agente en sesión para recibir conversaciones automáticamente.</summary>
    Task CambiarDisponibilidadAsync(bool disponible, CancellationToken ct);
}
