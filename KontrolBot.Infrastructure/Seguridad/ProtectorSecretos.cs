using KontrolBot.Application.Abstracciones;
using Microsoft.AspNetCore.DataProtection;

namespace KontrolBot.Infrastructure.Seguridad;

/// <summary>
/// Cifra con ASP.NET Core Data Protection. IMPORTANTE: si se pierden las llaves no se pueden descifrar
/// las cadenas de conexión guardadas; en servidor las llaves deben persistirse (DataProtection:RutaLlaves).
/// </summary>
internal sealed class ProtectorSecretos(IDataProtectionProvider proveedor) : IProtectorSecretos
{
    private readonly IDataProtector _protector = proveedor.CreateProtector("KontrolBot.Secretos.v1");

    public string Cifrar(string textoPlano) => _protector.Protect(textoPlano);

    public string Descifrar(string textoCifrado) => _protector.Unprotect(textoCifrado);
}
