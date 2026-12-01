using KontrolBot.Domain.Entities.Comun;
using Microsoft.AspNetCore.Diagnostics;

namespace KontrolBot.Api.Errores;

/// <summary>ReglaNegocioException → 422 con el mensaje. Cualquier otra excepción sigue al manejador por defecto (500 sin detalles).</summary>
public sealed class ManejadorReglasNegocio(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion, CancellationToken cancellationToken)
    {
        if (excepcion is not ReglaNegocioException)
        {
            return false;
        }

        contexto.Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails =
            {
                Title = "Operación no permitida",
                Detail = excepcion.Message,
                Status = StatusCodes.Status422UnprocessableEntity,
            },
        });
    }
}
