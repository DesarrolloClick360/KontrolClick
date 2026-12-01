namespace KontrolBot.Domain.Entities.Comun;

/// <summary>
/// Se lanza cuando una operación violaría una regla del negocio (abono mayor al saldo, moneda distinta…).
/// La API la traduce a una respuesta 422 con el mensaje; no es un error del sistema.
/// </summary>
public sealed class ReglaNegocioException(string mensaje) : Exception(mensaje);
