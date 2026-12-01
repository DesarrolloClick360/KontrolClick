using KontrolBot.Application.Abstracciones;
using KontrolBot.Application.Plataforma;
using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Plataforma;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Empresas;
using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Infrastructure.Multiempresa;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace KontrolBot.Infrastructure.Plataforma;

internal sealed class ServicioEmpresas(
    CatalogoDbContext catalogo,
    IServiceScopeFactory scopes,
    IProtectorSecretos protector,
    IConfiguration configuracion,
    TimeProvider reloj,
    ILogger<ServicioEmpresas> log) : IServicioEmpresas
{
    private const string MarcadorCodigo = "{codigo}";

    public async Task<IReadOnlyList<EmpresaResumenDto>> ListarAsync(CancellationToken ct)
    {
        var empresas = await catalogo.Empresas.AsNoTracking().Where(e => e.Activo).OrderBy(e => e.Codigo).ToListAsync(ct);
        return [.. empresas.Select(ComoResumen)];
    }

    public async Task<EmpresaDetalleDto?> ObtenerAsync(int empresaId, CancellationToken ct)
    {
        var empresa = await catalogo.Empresas.AsNoTracking().FirstOrDefaultAsync(e => e.Id == empresaId && e.Activo, ct);
        if (empresa is null)
        {
            return null;
        }

        await using var scope = scopes.CreateAsyncScope();
        var db = await AbrirBaseAsync(scope, empresaId, ct);
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var usuarios = await db.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.Nombres).ThenBy(u => u.Apellidos)
            .Select(u => new
            {
                u.Id, u.Nombres, u.Apellidos, u.Correo, u.Activo, u.EsAgente, u.BloqueadoHasta, u.UltimoAcceso,
                Roles = u.Roles.Select(r => r.Rol!.Nombre).ToList(),
            })
            .ToListAsync(ct);

        var lista = usuarios
            .Select(u => new UsuarioEmpresaDto(
                u.Id, $"{u.Nombres} {u.Apellidos}".Trim(), u.Correo, u.Activo, u.EsAgente,
                u.BloqueadoHasta > ahora, u.UltimoAcceso, u.Roles))
            .ToList();
        return new EmpresaDetalleDto(ComoResumen(empresa), lista.Count(u => u.Activo), lista);
    }

    public Task<CrearEmpresaRespuesta> CrearAsync(CrearEmpresaSolicitud solicitud, CancellationToken ct) =>
        CrearInternoAsync(solicitud, passwordAdmin: null, ct);

    /// <summary>passwordAdmin solo lo usa el arranque en desarrollo; desde el panel siempre se genera una temporal.</summary>
    internal async Task<CrearEmpresaRespuesta> CrearInternoAsync(CrearEmpresaSolicitud solicitud, string? passwordAdmin, CancellationToken ct)
    {
        var codigo = solicitud.Codigo.Trim().ToLowerInvariant();
        if (await catalogo.Empresas.AnyAsync(e => e.Codigo == codigo, ct))
        {
            throw new ReglaNegocioException($"Ya existe una empresa con el código '{codigo}'.");
        }

        var cadenaEmpresa = CadenaConexionEmpresa(codigo);

        if (passwordAdmin is not null)
        {
            PoliticaAcceso.ValidarPasswordNueva(passwordAdmin);
        }

        var empresa = new Empresa
        {
            Codigo = codigo,
            RazonSocial = solicitud.RazonSocial.Trim(),
            NombreComercial = string.IsNullOrWhiteSpace(solicitud.NombreComercial) ? null : solicitud.NombreComercial.Trim(),
            Nit = string.IsNullOrWhiteSpace(solicitud.Nit) ? null : solicitud.Nit.Trim(),
            Pais = CodigosIso.NormalizarPais(solicitud.Pais),
            Moneda = CodigosIso.NormalizarMoneda(solicitud.Moneda),
            ZonaHoraria = ValidarZonaHoraria(solicitud.ZonaHoraria),
            Plan = solicitud.Plan,
            MaxUsuarios = solicitud.MaxUsuarios,
            MaxChatbots = solicitud.MaxChatbots,
            Estado = EstadoEmpresa.Activa,
            FechaInicio = reloj.GetUtcNow().UtcDateTime,
            FechaVencimiento = Normalizar.ComoUtc(solicitud.FechaVencimiento),
            ConnectionStringCifrada = protector.Cifrar(cadenaEmpresa),
        };
        catalogo.Empresas.Add(empresa);
        await catalogo.SaveChangesAsync(ct);

        try
        {
            var password = passwordAdmin ?? GeneradorPasswordTemporal.Generar();
            var correoAdmin = await PrepararBaseAsync(
                empresa.Id, solicitud.AdminNombres, solicitud.AdminApellidos, solicitud.AdminCorreo, password,
                debeCambiar: passwordAdmin is null, ct);
            log.LogInformation("Empresa {Codigo} creada con su base y administrador.", codigo);
            return new CrearEmpresaRespuesta(empresa.Id, codigo, correoAdmin, password);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Sin base lista la empresa no debe quedar registrada. La base pudo quedar creada a medias:
            // reintentar con el mismo código vuelve a correr las migraciones sobre ella.
            log.LogError(ex, "Falló la preparación de la base de {Codigo}; se quita del catálogo.", codigo);
            catalogo.Empresas.Remove(empresa);
            await catalogo.SaveChangesAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task<string> PrepararBaseAsync(
        int empresaId, string nombres, string apellidos, string correo, string password, bool debeCambiar, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = await AbrirBaseAsync(scope, empresaId, ct);
        await db.Database.MigrateAsync(ct);
        await SembradorEmpresa.SembrarAsync(db, ct);

        var rolAdministrador = await db.Roles.FirstAsync(r => r.Nombre == SembradorEmpresa.RolAdministrador, ct);
        var correoNormalizado = Normalizar.Correo(correo);
        var administrador = new Usuario
        {
            Nombres = nombres.Trim(),
            Apellidos = apellidos.Trim(),
            Correo = correoNormalizado,
            PasswordHash = HasherPassword.Hashear(password),
            DebeCambiarPassword = debeCambiar,
            EsAgente = true,
        };
        administrador.Roles.Add(new UsuarioRol { Usuario = administrador, Rol = rolAdministrador });
        db.Usuarios.Add(administrador);
        await db.SaveChangesAsync(ct);
        return correoNormalizado;
    }

    public async Task<bool> ActualizarLicenciaAsync(int empresaId, ActualizarLicenciaSolicitud solicitud, CancellationToken ct)
    {
        var empresa = await catalogo.Empresas.FirstOrDefaultAsync(e => e.Id == empresaId && e.Activo, ct);
        if (empresa is null)
        {
            return false;
        }

        empresa.Plan = solicitud.Plan;
        empresa.MaxUsuarios = solicitud.MaxUsuarios;
        empresa.MaxChatbots = solicitud.MaxChatbots;
        empresa.FechaVencimiento = Normalizar.ComoUtc(solicitud.FechaVencimiento);
        await catalogo.SaveChangesAsync(ct);
        log.LogInformation("Licencia de {Codigo} actualizada: plan {Plan}, {MaxUsuarios} usuarios, vence {Vence}.",
            empresa.Codigo, empresa.Plan, empresa.MaxUsuarios, empresa.FechaVencimiento);
        return true;
    }

    public async Task<bool> CambiarEstadoAsync(int empresaId, EstadoEmpresa estado, CancellationToken ct)
    {
        var empresa = await catalogo.Empresas.FirstOrDefaultAsync(e => e.Id == empresaId && e.Activo, ct);
        if (empresa is null)
        {
            return false;
        }

        empresa.Estado = estado;
        await catalogo.SaveChangesAsync(ct);
        log.LogInformation("Empresa {Codigo} pasó a estado {Estado}.", empresa.Codigo, estado);
        return true;
    }

    public async Task<PasswordTemporalDto?> RestablecerPasswordAsync(int empresaId, int usuarioId, CancellationToken ct)
    {
        if (!await catalogo.Empresas.AnyAsync(e => e.Id == empresaId && e.Activo, ct))
        {
            return null;
        }

        await using var scope = scopes.CreateAsyncScope();
        var db = await AbrirBaseAsync(scope, empresaId, ct);
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId, ct);
        if (usuario is null)
        {
            return null;
        }

        var password = GeneradorPasswordTemporal.Generar();
        var ahora = reloj.GetUtcNow().UtcDateTime;
        usuario.PasswordHash = HasherPassword.Hashear(password);
        usuario.DebeCambiarPassword = true;
        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        await db.RefreshTokens
            .Where(t => t.UsuarioId == usuarioId && t.RevocadoEn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
        await db.SaveChangesAsync(ct);
        log.LogInformation("Contraseña restablecida por el master: empresa {EmpresaId}, usuario {UsuarioId}.", empresaId, usuarioId);
        return new PasswordTemporalDto(usuario.Correo, password);
    }

    private static async Task<EmpresaDbContext> AbrirBaseAsync(AsyncServiceScope scope, int empresaId, CancellationToken ct)
    {
        var resolutor = scope.ServiceProvider.GetRequiredService<ResolutorEmpresa>();
        if (!await resolutor.EstablecerParaAdministracionAsync(empresaId, ct))
        {
            throw new InvalidOperationException($"La empresa {empresaId} no existe en el catálogo.");
        }

        return scope.ServiceProvider.GetRequiredService<EmpresaDbContext>();
    }

    /// <summary>
    /// Con Plataforma:PlantillaConexionEmpresa se usa esa plantilla (servidor o credenciales distintos al catálogo).
    /// Sin plantilla, se toma la cadena del catálogo y solo cambia la base: kontrolbot_{codigo}.
    /// Así la contraseña del servidor vive en un solo lugar.
    /// </summary>
    private string CadenaConexionEmpresa(string codigo)
    {
        var plantilla = configuracion["Plataforma:PlantillaConexionEmpresa"];
        if (!string.IsNullOrWhiteSpace(plantilla))
        {
            if (!plantilla.Contains(MarcadorCodigo, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Plataforma:PlantillaConexionEmpresa debe incluir el marcador {MarcadorCodigo}.");
            }

            return plantilla.Replace(MarcadorCodigo, codigo, StringComparison.Ordinal);
        }

        var cadenaCatalogo = configuracion.GetConnectionString("Catalogo")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:Catalogo.");
        return new NpgsqlConnectionStringBuilder(cadenaCatalogo) { Database = $"kontrolbot_{codigo}" }.ConnectionString;
    }

    private static string ValidarZonaHoraria(string zona)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(zona.Trim()).Id;
        }
        catch (TimeZoneNotFoundException)
        {
            throw new ReglaNegocioException($"Zona horaria desconocida: '{zona}'. Usá el formato IANA, ej. America/Guatemala.");
        }
    }

    private static EmpresaResumenDto ComoResumen(Empresa e) => new(
        e.Id, e.Codigo, e.RazonSocial, e.NombreComercial, e.Pais, e.Moneda, e.Plan, e.Estado,
        e.FechaInicio, e.FechaVencimiento, e.MaxUsuarios, e.MaxChatbots);
}
