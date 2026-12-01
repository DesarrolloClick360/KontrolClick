using System.Globalization;
using System.Security.Claims;
using KontrolBot.Application.Abstracciones;
using KontrolBot.Application.Autenticacion;
using KontrolBot.Application.Comun;
using KontrolBot.Contracts.Autenticacion;
using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Seguridad;
using KontrolBot.Domain.Entities.Auditoria;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Plataforma;
using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Infrastructure.Multiempresa;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure.Autenticacion;

/// <summary>
/// Login de usuarios de empresa y del usuario master, con refresh tokens rotativos.
/// Los mensajes de error son genéricos a propósito: no revelan si la empresa o el correo existen.
/// </summary>
internal sealed class ServicioAutenticacion(
    IServiceProvider servicios,
    CatalogoDbContext catalogo,
    ResolutorEmpresa resolutor,
    ContextoEmpresa contexto,
    IGeneradorTokens generador,
    TimeProvider reloj,
    ILogger<ServicioAutenticacion> log) : IServicioAutenticacion
{
    private const string CredencialesInvalidas = "Credenciales incorrectas.";
    private const string CuentaBloqueada = "Cuenta bloqueada temporalmente por intentos fallidos. Intentá de nuevo en unos minutos.";
    private const string SesionInvalida = "La sesión expiró. Iniciá sesión de nuevo.";

    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    // ------------------------------------------------------------------ Empresa

    public async Task<Resultado<RespuestaAutenticacion>> IniciarSesionEmpresaAsync(
        LoginEmpresaSolicitud solicitud, string? ip, CancellationToken ct)
    {
        if (!await resolutor.EstablecerPorCodigoAsync(solicitud.CodigoEmpresa, ct))
        {
            HasherPassword.Verificar(solicitud.Password, null);
            return Resultado<RespuestaAutenticacion>.Falla(CredencialesInvalidas);
        }

        var db = BaseEmpresa();
        var correo = Normalizar.Correo(solicitud.Correo);
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo, ct);
        var ahora = Ahora;

        if (usuario is null || !usuario.Activo)
        {
            HasherPassword.Verificar(solicitud.Password, null);
            Auditar(db, null, correo, ResultadoAuditoria.Denegado, "Usuario inexistente o inactivo.", ip);
            await db.SaveChangesAsync(ct);
            return Resultado<RespuestaAutenticacion>.Falla(CredencialesInvalidas);
        }

        if (PoliticaAcceso.EstaBloqueada(usuario, ahora))
        {
            Auditar(db, usuario.Id, usuario.NombreCompleto, ResultadoAuditoria.Denegado, "Cuenta bloqueada.", ip);
            await db.SaveChangesAsync(ct);
            return Resultado<RespuestaAutenticacion>.Falla(CuentaBloqueada);
        }

        if (!HasherPassword.Verificar(solicitud.Password, usuario.PasswordHash))
        {
            PoliticaAcceso.RegistrarFallo(usuario, ahora);
            var bloqueada = PoliticaAcceso.EstaBloqueada(usuario, ahora);
            Auditar(db, usuario.Id, usuario.NombreCompleto, ResultadoAuditoria.Denegado,
                bloqueada ? "Contraseña incorrecta: cuenta bloqueada." : "Contraseña incorrecta.", ip);
            await db.SaveChangesAsync(ct);
            return Resultado<RespuestaAutenticacion>.Falla(bloqueada ? CuentaBloqueada : CredencialesInvalidas);
        }

        PoliticaAcceso.RegistrarExito(usuario, ahora);
        var (respuesta, _) = await EmitirSesionEmpresaAsync(db, usuario, ip, ct);
        Auditar(db, usuario.Id, usuario.NombreCompleto, ResultadoAuditoria.Exitoso, null, ip);
        await db.SaveChangesAsync(ct);
        return Resultado<RespuestaAutenticacion>.Ok(respuesta);
    }

    private async Task<(RespuestaAutenticacion Respuesta, string HashRefresh)> EmitirSesionEmpresaAsync(
        EmpresaDbContext db, Usuario usuario, string? ip, CancellationToken ct)
    {
        var roles = await db.UsuariosRoles
            .Where(ur => ur.UsuarioId == usuario.Id && ur.Rol!.Activo)
            .Select(ur => ur.Rol!.Nombre)
            .ToListAsync(ct);
        var permisos = await PermisosEfectivosAsync(db, usuario.Id, ct);
        var nombreEmpresa = await catalogo.Empresas
            .Where(e => e.Id == contexto.EmpresaId)
            .Select(e => e.NombreComercial ?? e.RazonSocial)
            .FirstAsync(ct);

        var claims = ClaimsBase(usuario.Id, usuario.NombreCompleto, usuario.Correo, TiposSesion.Empresa, usuario.DebeCambiarPassword);
        claims.Add(new Claim(ClaimsKontrol.EmpresaId, contexto.EmpresaId.ToString(CultureInfo.InvariantCulture)));
        claims.Add(new Claim(ClaimsKontrol.EmpresaCodigo, contexto.Codigo));
        claims.AddRange(roles.Select(r => new Claim(ClaimsKontrol.Rol, r)));
        claims.AddRange(permisos.Select(p => new Claim(ClaimsKontrol.Permiso, p)));

        var acceso = generador.GenerarAcceso(claims);
        var (plano, hash) = TokensRefresh.Generar();
        var expiraRefresh = Ahora.Add(generador.VigenciaRefresh);
        db.RefreshTokens.Add(new RefreshToken
        {
            UsuarioId = usuario.Id,
            TokenHash = hash,
            ExpiraEn = expiraRefresh,
            IpCreacion = Normalizar.Recortar(ip, 45),
        });

        var sesion = new UsuarioSesionDto(
            usuario.Id, usuario.NombreCompleto, usuario.Correo, EsMaster: false,
            contexto.Codigo, nombreEmpresa, usuario.DebeCambiarPassword, roles, permisos);
        return (new RespuestaAutenticacion(acceso.Token, acceso.ExpiraEn, plano, expiraRefresh, sesion), hash);
    }

    /// <summary>Permisos de sus roles activos, más las excepciones del usuario (conceder o quitar).</summary>
    private static async Task<List<string>> PermisosEfectivosAsync(EmpresaDbContext db, int usuarioId, CancellationToken ct)
    {
        var deRoles = await db.UsuariosRoles
            .Where(ur => ur.UsuarioId == usuarioId && ur.Rol!.Activo)
            .SelectMany(ur => ur.Rol!.Permisos.Select(rp => rp.Permiso!.Codigo))
            .ToListAsync(ct);
        var excepciones = await db.UsuariosPermisos
            .Where(up => up.UsuarioId == usuarioId)
            .Select(up => new { up.Permiso!.Codigo, up.Concedido })
            .ToListAsync(ct);

        var efectivos = deRoles.ToHashSet(StringComparer.Ordinal);
        foreach (var excepcion in excepciones)
        {
            if (excepcion.Concedido)
            {
                efectivos.Add(excepcion.Codigo);
            }
            else
            {
                efectivos.Remove(excepcion.Codigo);
            }
        }

        return [.. efectivos.Order(StringComparer.Ordinal)];
    }

    // ------------------------------------------------------------------ Master

    public async Task<Resultado<RespuestaAutenticacion>> IniciarSesionMasterAsync(
        LoginMasterSolicitud solicitud, string? ip, CancellationToken ct)
    {
        var correo = Normalizar.Correo(solicitud.Correo);
        var usuario = await catalogo.UsuariosMaster.FirstOrDefaultAsync(u => u.Correo == correo, ct);
        var ahora = Ahora;

        if (usuario is null || !usuario.Activo)
        {
            HasherPassword.Verificar(solicitud.Password, null);
            log.LogWarning("Login master fallido para {Correo} desde {Ip}: usuario inexistente o inactivo.", correo, ip);
            return Resultado<RespuestaAutenticacion>.Falla(CredencialesInvalidas);
        }

        if (PoliticaAcceso.EstaBloqueada(usuario, ahora))
        {
            log.LogWarning("Login master rechazado para {Correo}: cuenta bloqueada.", correo);
            return Resultado<RespuestaAutenticacion>.Falla(CuentaBloqueada);
        }

        if (!HasherPassword.Verificar(solicitud.Password, usuario.PasswordHash))
        {
            PoliticaAcceso.RegistrarFallo(usuario, ahora);
            await catalogo.SaveChangesAsync(ct);
            log.LogWarning("Login master fallido para {Correo} desde {Ip}.", correo, ip);
            return Resultado<RespuestaAutenticacion>.Falla(
                PoliticaAcceso.EstaBloqueada(usuario, ahora) ? CuentaBloqueada : CredencialesInvalidas);
        }

        PoliticaAcceso.RegistrarExito(usuario, ahora);
        var (respuesta, _) = EmitirSesionMaster(usuario, ip);
        await catalogo.SaveChangesAsync(ct);
        log.LogInformation("Login master exitoso de {Correo} desde {Ip}.", correo, ip);
        return Resultado<RespuestaAutenticacion>.Ok(respuesta);
    }

    private (RespuestaAutenticacion Respuesta, string HashRefresh) EmitirSesionMaster(UsuarioMaster usuario, string? ip)
    {
        var claims = ClaimsBase(usuario.Id, usuario.NombreCompleto, usuario.Correo, TiposSesion.Master, usuario.DebeCambiarPassword);
        var acceso = generador.GenerarAcceso(claims);
        var (plano, hash) = TokensRefresh.Generar();
        var expiraRefresh = Ahora.Add(generador.VigenciaRefresh);
        catalogo.RefreshTokensMaster.Add(new RefreshTokenMaster
        {
            UsuarioMasterId = usuario.Id,
            TokenHash = hash,
            ExpiraEn = expiraRefresh,
            IpCreacion = Normalizar.Recortar(ip, 45),
        });

        var sesion = new UsuarioSesionDto(
            usuario.Id, usuario.NombreCompleto, usuario.Correo, EsMaster: true,
            CodigoEmpresa: null, NombreEmpresa: null, usuario.DebeCambiarPassword, Roles: [], Permisos: []);
        return (new RespuestaAutenticacion(acceso.Token, acceso.ExpiraEn, plano, expiraRefresh, sesion), hash);
    }

    // ------------------------------------------------------------------ Renovar / cerrar

    public async Task<Resultado<RespuestaAutenticacion>> RenovarAsync(
        RenovarTokenSolicitud solicitud, string? ip, CancellationToken ct)
    {
        var hash = TokensRefresh.Hashear(solicitud.RefreshToken);
        var ahora = Ahora;

        if (string.IsNullOrWhiteSpace(solicitud.CodigoEmpresa))
        {
            var tokenMaster = await catalogo.RefreshTokensMaster
                .Include(t => t.UsuarioMaster)
                .FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
            if (tokenMaster?.UsuarioMaster is null)
            {
                return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
            }

            if (tokenMaster.RevocadoEn is not null)
            {
                await catalogo.RefreshTokensMaster
                    .Where(t => t.UsuarioMasterId == tokenMaster.UsuarioMasterId && t.RevocadoEn == null)
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
                log.LogWarning("Refresh token master reutilizado (usuario {UsuarioId}, ip {Ip}): se cerraron todas sus sesiones.",
                    tokenMaster.UsuarioMasterId, ip);
                return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
            }

            if (tokenMaster.ExpiraEn <= ahora || !tokenMaster.UsuarioMaster.Activo)
            {
                return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
            }

            var (respuestaMaster, nuevoHashMaster) = EmitirSesionMaster(tokenMaster.UsuarioMaster, ip);
            tokenMaster.RevocadoEn = ahora;
            tokenMaster.ReemplazadoPorHash = nuevoHashMaster;
            await catalogo.SaveChangesAsync(ct);
            return Resultado<RespuestaAutenticacion>.Ok(respuestaMaster);
        }

        if (!await resolutor.EstablecerPorCodigoAsync(solicitud.CodigoEmpresa, ct))
        {
            return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
        }

        var db = BaseEmpresa();
        var token = await db.RefreshTokens.Include(t => t.Usuario).FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (token?.Usuario is null)
        {
            return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
        }

        if (token.RevocadoEn is not null)
        {
            // Un token ya usado vuelve a llegar: alguien lo copió. Se cierran todas las sesiones del usuario.
            await db.RefreshTokens
                .Where(t => t.UsuarioId == token.UsuarioId && t.RevocadoEn == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
            Auditar(db, token.UsuarioId, token.Usuario.NombreCompleto, ResultadoAuditoria.Denegado,
                "Refresh token reutilizado: se cerraron todas las sesiones.", ip);
            await db.SaveChangesAsync(ct);
            return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
        }

        if (token.ExpiraEn <= ahora || !token.Usuario.Activo || PoliticaAcceso.EstaBloqueada(token.Usuario, ahora))
        {
            return Resultado<RespuestaAutenticacion>.Falla(SesionInvalida);
        }

        var (respuesta, nuevoHash) = await EmitirSesionEmpresaAsync(db, token.Usuario, ip, ct);
        token.RevocadoEn = ahora;
        token.ReemplazadoPorHash = nuevoHash;
        await db.SaveChangesAsync(ct);
        return Resultado<RespuestaAutenticacion>.Ok(respuesta);
    }

    public async Task CerrarSesionAsync(RenovarTokenSolicitud solicitud, CancellationToken ct)
    {
        var hash = TokensRefresh.Hashear(solicitud.RefreshToken);
        var ahora = Ahora;

        if (string.IsNullOrWhiteSpace(solicitud.CodigoEmpresa))
        {
            await catalogo.RefreshTokensMaster
                .Where(t => t.TokenHash == hash && t.RevocadoEn == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
            return;
        }

        if (await resolutor.EstablecerPorCodigoAsync(solicitud.CodigoEmpresa, ct))
        {
            await BaseEmpresa().RefreshTokens
                .Where(t => t.TokenHash == hash && t.RevocadoEn == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
        }
    }

    // ------------------------------------------------------------------ Contraseña

    public async Task<Resultado<bool>> CambiarPasswordAsync(
        int usuarioId, bool esMaster, CambiarPasswordSolicitud solicitud, CancellationToken ct)
    {
        PoliticaAcceso.ValidarPasswordNueva(solicitud.PasswordNueva, solicitud.PasswordActual);
        var ahora = Ahora;

        if (esMaster)
        {
            var master = await catalogo.UsuariosMaster.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo, ct);
            if (master is null || !HasherPassword.Verificar(solicitud.PasswordActual, master.PasswordHash))
            {
                return Resultado<bool>.Falla("La contraseña actual no es correcta.");
            }

            master.PasswordHash = HasherPassword.Hashear(solicitud.PasswordNueva);
            master.DebeCambiarPassword = false;
            await catalogo.RefreshTokensMaster
                .Where(t => t.UsuarioMasterId == usuarioId && t.RevocadoEn == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
            await catalogo.SaveChangesAsync(ct);
            return Resultado<bool>.Ok(true);
        }

        var db = BaseEmpresa();
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo, ct);
        if (usuario is null || !HasherPassword.Verificar(solicitud.PasswordActual, usuario.PasswordHash))
        {
            return Resultado<bool>.Falla("La contraseña actual no es correcta.");
        }

        usuario.PasswordHash = HasherPassword.Hashear(solicitud.PasswordNueva);
        usuario.DebeCambiarPassword = false;
        // Cambiar la contraseña cierra las demás sesiones abiertas.
        await db.RefreshTokens
            .Where(t => t.UsuarioId == usuarioId && t.RevocadoEn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevocadoEn, (DateTime?)ahora), ct);
        Auditar(db, usuario.Id, usuario.NombreCompleto, ResultadoAuditoria.Exitoso, null, null, "Cambio de contraseña");
        await db.SaveChangesAsync(ct);
        return Resultado<bool>.Ok(true);
    }

    // ------------------------------------------------------------------ Apoyo

    /// <summary>Se pide después de establecer la empresa: antes no se puede abrir su base.</summary>
    private EmpresaDbContext BaseEmpresa() => servicios.GetRequiredService<EmpresaDbContext>();

    private static List<Claim> ClaimsBase(int id, string nombre, string correo, string tipo, bool debeCambiarPassword)
    {
        var claims = new List<Claim>
        {
            new(ClaimsKontrol.UsuarioId, id.ToString(CultureInfo.InvariantCulture)),
            new(ClaimsKontrol.Nombre, nombre),
            new(ClaimsKontrol.Correo, correo),
            new(ClaimsKontrol.Tipo, tipo),
            new("jti", Guid.NewGuid().ToString("N")),
        };
        if (debeCambiarPassword)
        {
            claims.Add(new Claim(ClaimsKontrol.DebeCambiarPassword, "true"));
        }

        return claims;
    }

    private void Auditar(
        EmpresaDbContext db, int? usuarioId, string? nombre, ResultadoAuditoria resultado, string? observaciones, string? ip,
        string accion = "Inicio de sesión") =>
        db.RegistrosAuditoria.Add(new RegistroAuditoria
        {
            UsuarioId = usuarioId,
            UsuarioNombre = Normalizar.Recortar(nombre, 150),
            FechaHoraUtc = Ahora,
            Modulo = ModuloSistema.Usuarios,
            Accion = accion,
            Resultado = resultado,
            Observaciones = observaciones,
            DireccionIp = Normalizar.Recortar(ip, 45),
        });
}
