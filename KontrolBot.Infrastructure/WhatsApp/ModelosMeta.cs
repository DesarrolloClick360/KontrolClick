using System.Text.Json.Serialization;

namespace KontrolBot.Infrastructure.WhatsApp;

// Payload de webhooks de WhatsApp Cloud API. Solo los campos que usamos; el resto se ignora.

internal sealed class NotificacionMeta
{
    [JsonPropertyName("object")] public string? Objeto { get; set; }
    [JsonPropertyName("entry")] public List<EntradaMeta> Entradas { get; set; } = [];
}

internal sealed class EntradaMeta
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("changes")] public List<CambioMeta> Cambios { get; set; } = [];
}

internal sealed class CambioMeta
{
    [JsonPropertyName("field")] public string? Campo { get; set; }
    [JsonPropertyName("value")] public ValorMeta? Valor { get; set; }
}

internal sealed class ValorMeta
{
    [JsonPropertyName("metadata")] public MetadatosMeta? Metadatos { get; set; }
    [JsonPropertyName("contacts")] public List<ContactoMeta> Contactos { get; set; } = [];
    [JsonPropertyName("messages")] public List<MensajeMeta> Mensajes { get; set; } = [];
    [JsonPropertyName("statuses")] public List<EstadoMeta> Estados { get; set; } = [];
}

internal sealed class MetadatosMeta
{
    [JsonPropertyName("display_phone_number")] public string? NumeroVisible { get; set; }
    [JsonPropertyName("phone_number_id")] public string? PhoneNumberId { get; set; }
}

internal sealed class ContactoMeta
{
    [JsonPropertyName("profile")] public PerfilMeta? Perfil { get; set; }
    /// <summary>Número del usuario. Puede no venir si el usuario usa nombre de usuario.</summary>
    [JsonPropertyName("wa_id")] public string? WaId { get; set; }
    /// <summary>BSUID.</summary>
    [JsonPropertyName("user_id")] public string? UserId { get; set; }
}

internal sealed class PerfilMeta
{
    [JsonPropertyName("name")] public string? Nombre { get; set; }
}

internal sealed class MensajeMeta
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("from")] public string? De { get; set; }
    [JsonPropertyName("from_user_id")] public string? DeUserId { get; set; }
    [JsonPropertyName("timestamp")] public string? Timestamp { get; set; }
    [JsonPropertyName("type")] public string? Tipo { get; set; }
    [JsonPropertyName("text")] public TextoMeta? Texto { get; set; }
    [JsonPropertyName("interactive")] public InteractivoMeta? Interactivo { get; set; }
    [JsonPropertyName("button")] public BotonPlantillaMeta? Boton { get; set; }
    [JsonPropertyName("image")] public MediaMeta? Imagen { get; set; }
    [JsonPropertyName("sticker")] public MediaMeta? Sticker { get; set; }
    [JsonPropertyName("document")] public MediaMeta? Documento { get; set; }
    [JsonPropertyName("audio")] public MediaMeta? Audio { get; set; }
    [JsonPropertyName("video")] public MediaMeta? Video { get; set; }
    [JsonPropertyName("location")] public UbicacionMeta? Ubicacion { get; set; }
}

internal sealed class TextoMeta
{
    [JsonPropertyName("body")] public string? Cuerpo { get; set; }
}

internal sealed class InteractivoMeta
{
    [JsonPropertyName("type")] public string? Tipo { get; set; }
    [JsonPropertyName("button_reply")] public RespuestaInteractivaMeta? RespuestaBoton { get; set; }
    [JsonPropertyName("list_reply")] public RespuestaInteractivaMeta? RespuestaLista { get; set; }
}

internal sealed class RespuestaInteractivaMeta
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("title")] public string? Titulo { get; set; }
}

/// <summary>Botón de respuesta rápida de una plantilla.</summary>
internal sealed class BotonPlantillaMeta
{
    [JsonPropertyName("payload")] public string? Payload { get; set; }
    [JsonPropertyName("text")] public string? Texto { get; set; }
}

internal sealed class MediaMeta
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    [JsonPropertyName("mime_type")] public string? MimeType { get; set; }
    [JsonPropertyName("caption")] public string? Leyenda { get; set; }
    [JsonPropertyName("filename")] public string? NombreArchivo { get; set; }
}

internal sealed class UbicacionMeta
{
    [JsonPropertyName("latitude")] public double? Latitud { get; set; }
    [JsonPropertyName("longitude")] public double? Longitud { get; set; }
    [JsonPropertyName("name")] public string? Nombre { get; set; }
    [JsonPropertyName("address")] public string? Direccion { get; set; }
}

internal sealed class EstadoMeta
{
    [JsonPropertyName("id")] public string? Id { get; set; }
    /// <summary>sent, delivered, read, failed.</summary>
    [JsonPropertyName("status")] public string? Estado { get; set; }
    [JsonPropertyName("timestamp")] public string? Timestamp { get; set; }
    [JsonPropertyName("errors")] public List<ErrorMeta> Errores { get; set; } = [];
}

internal sealed class ErrorMeta
{
    [JsonPropertyName("code")] public int? Codigo { get; set; }
    [JsonPropertyName("title")] public string? Titulo { get; set; }
    [JsonPropertyName("message")] public string? Mensaje { get; set; }
    [JsonPropertyName("error_data")] public DatosErrorMeta? Datos { get; set; }
}

internal sealed class DatosErrorMeta
{
    [JsonPropertyName("details")] public string? Detalle { get; set; }
}
