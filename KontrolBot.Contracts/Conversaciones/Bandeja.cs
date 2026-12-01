using System.ComponentModel.DataAnnotations;
using KontrolBot.Contracts.Enums;

namespace KontrolBot.Contracts.Conversaciones;

public sealed record ConversacionResumenDto(
    int Id,
    int ClienteId,
    string ClienteNombre,
    string? ClienteTelefono,
    EstadoConversacion Estado,
    int? EquipoId,
    string? EquipoNombre,
    int? AgenteAsignadoId,
    string? AgenteNombre,
    DateTime IniciadaEn,
    DateTime? UltimoMensajeEn,
    string? UltimoMensajeResumen,
    int MensajesNoLeidos,
    bool VentanaAbierta,
    DateTime? VentanaCierraEn);

public sealed record MensajeDto(
    long Id,
    DireccionMensaje Direccion,
    RemitenteTipo Remitente,
    string? AgenteNombre,
    TipoMensaje Tipo,
    string? Contenido,
    EstadoEntrega Estado,
    string? ErrorDetalle,
    DateTime CreadoEn);

/// <summary>Filtros de la bandeja. Sin filtros: todas las conversaciones abiertas, las más recientes primero.</summary>
public sealed record FiltroBandeja(
    EstadoConversacion? Estado = null,
    int? EquipoId = null,
    bool SoloMias = false,
    bool IncluirCerradas = false,
    [Range(1, 200)] int Cantidad = 50);

public sealed record EnviarMensajeSolicitud([Required, MaxLength(4096)] string Texto);

/// <summary>A un agente (queda asignada) o a un equipo (queda en espera). Al menos uno.</summary>
public sealed record TransferirSolicitud(int? AgenteId, int? EquipoId);

public sealed record DisponibilidadSolicitud(bool Disponible);
