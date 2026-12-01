using System.ComponentModel.DataAnnotations;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Domain.Entities.Conversaciones;

/// <summary>Id propio (no el de WhatsApp, que vence cada 24 h). Identidad del chat: Cliente + Chatbot.</summary>
public class Conversacion : EntidadBase
{
    public int ChatbotId { get; set; }
    public int ClienteId { get; set; }
    public EstadoConversacion Estado { get; set; } = EstadoConversacion.Bot;
    public int? EquipoId { get; set; }
    public int? AgenteAsignadoId { get; set; }

    public DateTime IniciadaEn { get; set; }
    public DateTime? UltimoMensajeEn { get; set; }
    [MaxLength(200)] public string? UltimoMensajeResumen { get; set; }
    /// <summary>Último mensaje del cliente: define si la ventana de 24 h de WhatsApp sigue abierta.</summary>
    public DateTime? UltimoMensajeClienteEn { get; set; }
    public int MensajesNoLeidos { get; set; }
    [MaxLength(1000)] public string? Notas { get; set; }
    public DateTime? CerradaEn { get; set; }
    public int? CerradaPorId { get; set; }
    /// <summary>Concurrencia optimista (xmin en PostgreSQL): si dos agentes la toman a la vez, el segundo recibe un aviso.</summary>
    [Timestamp] public uint Version { get; set; }
    /// <summary>Ventana de 24 h de WhatsApp. Recibe la hora actual (TimeProvider) para poder probarla.</summary>
    public bool VentanaAbierta(DateTime ahoraUtc) => UltimoMensajeClienteEn.HasValue && UltimoMensajeClienteEn.Value > ahoraUtc.AddHours(-24);

    /// <summary>Cuándo se cierra la ventana de 24 h (null si el cliente nunca escribió).</summary>
    public DateTime? VentanaCierraEn => UltimoMensajeClienteEn?.AddHours(24);

    public bool EstaCerrada => Estado == EstadoConversacion.Cerrada;

    /// <summary>Un agente toma la conversación. Si ya la atiende otro agente, hay que transferirla.</summary>
    public void Tomar(int agenteId)
    {
        ValidarAbierta();
        if (Estado == EstadoConversacion.Agente && AgenteAsignadoId is { } actual && actual != agenteId)
        {
            throw new ReglaNegocioException("La conversación ya la atiende otro agente: pedile que te la transfiera.");
        }

        Estado = EstadoConversacion.Agente;
        AgenteAsignadoId = agenteId;
    }

    /// <summary>
    /// A un agente (queda asignada) o solo a un equipo (queda en espera para quien la tome).
    /// Siempre hay que indicar al menos uno de los dos.
    /// </summary>
    public void Transferir(int? agenteId, int? equipoId)
    {
        ValidarAbierta();
        if (agenteId is null && equipoId is null)
        {
            throw new ReglaNegocioException("Indicá el agente o el equipo al que se transfiere.");
        }

        if (equipoId is not null)
        {
            EquipoId = equipoId;
        }

        if (agenteId is not null)
        {
            Estado = EstadoConversacion.Agente;
            AgenteAsignadoId = agenteId;
        }
        else
        {
            Estado = EstadoConversacion.EsperandoAgente;
            AgenteAsignadoId = null;
        }
    }

    /// <summary>El bot vuelve a atender (ej. el cliente ya fue ayudado y puede seguir con el menú).</summary>
    public void DevolverAlBot()
    {
        ValidarAbierta();
        Estado = EstadoConversacion.Bot;
        AgenteAsignadoId = null;
    }

    public void Cerrar(int? usuarioId, DateTime ahoraUtc)
    {
        ValidarAbierta();
        Estado = EstadoConversacion.Cerrada;
        CerradaEn = ahoraUtc;
        CerradaPorId = usuarioId;
    }

    public void MarcarLeida() => MensajesNoLeidos = 0;

    /// <summary>
    /// Un agente solo responde si la tiene asignada (evita que dos personas le escriban al cliente a la vez)
    /// y si la ventana de 24 h sigue abierta (fuera de ella WhatsApp solo admite plantillas aprobadas).
    /// </summary>
    public void ValidarRespuestaDeAgente(int agenteId, DateTime ahoraUtc)
    {
        ValidarAbierta();
        if (Estado != EstadoConversacion.Agente || AgenteAsignadoId != agenteId)
        {
            throw new ReglaNegocioException("Tomá la conversación antes de responder.");
        }

        if (!VentanaAbierta(ahoraUtc))
        {
            throw new ReglaNegocioException(
                "Pasaron más de 24 horas desde el último mensaje del cliente: WhatsApp solo permite escribirle con una plantilla aprobada.");
        }
    }

    private void ValidarAbierta()
    {
        if (EstaCerrada)
        {
            throw new ReglaNegocioException("La conversación está cerrada.");
        }
    }

    public ICollection<Mensaje> Mensajes { get; set; } = [];
}
