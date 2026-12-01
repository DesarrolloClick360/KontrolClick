namespace KontrolBot.Application.Abstracciones;

/// <summary>Cifra secretos que se guardan en base (cadenas de conexión, tokens de Meta).</summary>
public interface IProtectorSecretos
{
    string Cifrar(string textoPlano);
    string Descifrar(string textoCifrado);
}
