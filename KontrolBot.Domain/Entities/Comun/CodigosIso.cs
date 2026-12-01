namespace KontrolBot.Domain.Entities.Comun;

/// <summary>Normaliza y valida códigos ISO de moneda y país antes de guardarlos.</summary>
public static class CodigosIso
{
    /// <summary>ISO 4217 en mayúsculas: GTQ, USD, PAB…</summary>
    public static string NormalizarMoneda(string? codigo) => Normalizar(codigo, 3, "moneda (ISO 4217)");

    /// <summary>ISO 3166-1 alfa-2 en mayúsculas: GT, PA, SV…</summary>
    public static string NormalizarPais(string? codigo) => Normalizar(codigo, 2, "país (ISO 3166-1)");

    // Códigos de país telefónicos de la región. El +1 se omite a propósito: lo comparten EE. UU., Canadá,
    // República Dominicana, Puerto Rico y otros, así que no alcanza para saber el país.
    private static readonly (string Prefijo, string Pais)[] PrefijosTelefonicos =
    [
        ("502", "GT"), ("503", "SV"), ("504", "HN"), ("505", "NI"), ("506", "CR"), ("507", "PA"),
        ("591", "BO"), ("593", "EC"), ("595", "PY"), ("598", "UY"),
        ("52", "MX"), ("53", "CU"), ("54", "AR"), ("56", "CL"), ("57", "CO"), ("58", "VE"), ("51", "PE"),
        ("34", "ES"),
    ];

    /// <summary>País (ISO alfa-2) a partir de un teléfono E.164 ("+50766554433" → "PA"). Null si no se reconoce.</summary>
    public static string? PaisPorTelefono(string? telefonoE164)
    {
        if (string.IsNullOrWhiteSpace(telefonoE164))
        {
            return null;
        }

        var digitos = telefonoE164.TrimStart('+');
        // Los de 3 dígitos van primero en la lista, así "502" gana sobre un eventual "50".
        foreach (var (prefijo, pais) in PrefijosTelefonicos)
        {
            if (digitos.StartsWith(prefijo, StringComparison.Ordinal))
            {
                return pais;
            }
        }

        return null;
    }

    private static string Normalizar(string? codigo, int largo, string nombre)
    {
        var valor = (codigo ?? string.Empty).Trim().ToUpperInvariant();
        if (valor.Length != largo || !valor.All(char.IsAsciiLetterUpper))
        {
            throw new ReglaNegocioException($"Código de {nombre} inválido: '{codigo}'.");
        }

        return valor;
    }
}
