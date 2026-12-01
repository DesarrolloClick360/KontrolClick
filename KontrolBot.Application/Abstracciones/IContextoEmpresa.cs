namespace KontrolBot.Application.Abstracciones;

/// <summary>
/// Empresa de la solicitud o del proceso en curso. Se establece una sola vez por scope
/// (middleware de autenticación, webhook o proceso programado). Sin empresa establecida
/// no se puede abrir la base de la empresa: falla cerrado.
/// </summary>
public interface IContextoEmpresa
{
    bool Resuelta { get; }
    int EmpresaId { get; }
    string Codigo { get; }
    string ZonaHoraria { get; }
    string Moneda { get; }
    /// <summary>ISO 3166-1 alfa-2 del país sede.</summary>
    string Pais { get; }

    /// <summary>Fecha local de la empresa. Base de vencimientos y recordatorios.</summary>
    DateOnly Hoy();
}
