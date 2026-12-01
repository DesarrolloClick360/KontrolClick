using KontrolBot.Contracts.Enums;
using KontrolBot.Contracts.Plataforma;
using KontrolBot.Application.Abstracciones;
using KontrolBot.Domain.Entities.Chatbots;
using KontrolBot.Domain.Entities.Empresas;
using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Comun;
using KontrolBot.Domain.Entities.Plataforma;
using KontrolBot.Infrastructure.Multiempresa;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using KontrolBot.Infrastructure.Plataforma;
using KontrolBot.Infrastructure.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure.Persistencia;

/// <summary>
/// Al arrancar: migra el catálogo, crea el primer usuario master si no hay ninguno,
/// crea libany en desarrollo y migra y siembra la base de cada empresa.
/// Una empresa con error no detiene a las demás: se registra en el log y se sigue.
/// </summary>
public static class InicializadorBases
{
    private const string CodigoLibany = "libany";

    public static async Task InicializarBasesAsync(
        this IServiceProvider servicios,
        IConfiguration configuracion,
        bool esDesarrollo,
        CancellationToken ct = default)
    {
        var log = servicios.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(InicializadorBases));
        List<int> empresas;

        await using (var scope = servicios.CreateAsyncScope())
        {
            var catalogo = scope.ServiceProvider.GetRequiredService<CatalogoDbContext>();
            await catalogo.Database.MigrateAsync(ct);
            log.LogInformation("Catálogo migrado.");

            await SembrarMasterAsync(catalogo, configuracion, log, ct);

            if (esDesarrollo)
            {
                await CrearLibanyAsync(scope.ServiceProvider, catalogo, configuracion, log, ct);
                await ConfigurarWhatsAppLibanyAsync(servicios, catalogo, configuracion, log, ct);
            }

            empresas = await catalogo.Empresas.Where(e => e.Activo).Select(e => e.Id).ToListAsync(ct);
        }

        var fallidas = 0;
        foreach (var empresaId in empresas)
        {
            await using var scope = servicios.CreateAsyncScope();
            try
            {
                var resolutor = scope.ServiceProvider.GetRequiredService<ResolutorEmpresa>();
                if (!await resolutor.EstablecerParaAdministracionAsync(empresaId, ct))
                {
                    continue;
                }

                var baseEmpresa = scope.ServiceProvider.GetRequiredService<EmpresaDbContext>();
                await baseEmpresa.Database.MigrateAsync(ct);
                await SembradorEmpresa.SembrarAsync(baseEmpresa, ct);
                log.LogInformation("Base de la empresa {EmpresaId} migrada y sembrada.", empresaId);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                fallidas++;
                log.LogError(ex, "No se pudo preparar la base de la empresa {EmpresaId}.", empresaId);
            }
        }

        log.LogInformation("Empresas: {Total} en total, {Fallidas} con error.", empresas.Count, fallidas);
    }

    /// <summary>
    /// Solo si no existe ningún master. La contraseña inicial viene de user-secrets / variables de entorno
    /// y se exige cambiarla en el primer ingreso.
    /// </summary>
    private static async Task SembrarMasterAsync(CatalogoDbContext catalogo, IConfiguration configuracion, ILogger log, CancellationToken ct)
    {
        if (await catalogo.UsuariosMaster.AnyAsync(ct))
        {
            return;
        }

        var correo = configuracion["Plataforma:Master:Correo"];
        var password = configuracion["Plataforma:Master:PasswordInicial"];
        if (string.IsNullOrWhiteSpace(correo) || string.IsNullOrWhiteSpace(password))
        {
            log.LogWarning("No hay usuario master. Configurá Plataforma:Master:Correo y Plataforma:Master:PasswordInicial para crearlo.");
            return;
        }

        PoliticaAcceso.ValidarPasswordNueva(password);
        catalogo.UsuariosMaster.Add(new UsuarioMaster
        {
            Nombres = configuracion["Plataforma:Master:Nombres"] ?? "Administrador",
            Apellidos = configuracion["Plataforma:Master:Apellidos"] ?? "Plataforma",
            Correo = Normalizar.Correo(correo),
            PasswordHash = HasherPassword.Hashear(password),
            DebeCambiarPassword = true,
        });
        await catalogo.SaveChangesAsync(ct);
        log.LogInformation("Usuario master creado: {Correo}. Debe cambiar la contraseña en su primer ingreso.", Normalizar.Correo(correo));
    }

    /// <summary>Librería y Variedades Any: empresa interna permanente. En desarrollo se crea sola con el mismo flujo del panel.</summary>
    private static async Task CrearLibanyAsync(
        IServiceProvider servicios, CatalogoDbContext catalogo, IConfiguration configuracion, ILogger log, CancellationToken ct)
    {
        var correoAdmin = configuracion["Desarrollo:Libany:AdminCorreo"];
        var passwordAdmin = configuracion["Desarrollo:Libany:AdminPassword"];
        if (string.IsNullOrWhiteSpace(correoAdmin) || string.IsNullOrWhiteSpace(passwordAdmin)
            || await catalogo.Empresas.AnyAsync(e => e.Codigo == CodigoLibany, ct))
        {
            return;
        }

        var solicitud = new CrearEmpresaSolicitud(
            Codigo: CodigoLibany,
            RazonSocial: "Librería y Variedades Any",
            NombreComercial: "Librería Any",
            Nit: null,
            Pais: "GT",
            Moneda: "GTQ",
            ZonaHoraria: "America/Guatemala",
            Plan: PlanSuscripcion.Empresarial,
            MaxUsuarios: 10,
            MaxChatbots: 2,
            FechaVencimiento: null,
            AdminNombres: configuracion["Desarrollo:Libany:AdminNombres"] ?? "Administrador",
            AdminApellidos: configuracion["Desarrollo:Libany:AdminApellidos"] ?? "Libany",
            AdminCorreo: correoAdmin);

        await servicios.GetRequiredService<ServicioEmpresas>().CrearInternoAsync(solicitud, passwordAdmin, ct);
        log.LogInformation("Empresa libany creada con su administrador {Correo}.", Normalizar.Correo(correoAdmin));
    }

    /// <summary>
    /// Desarrollo: conecta el número de prueba de Meta con libany (chatbot, menú, canal y enrutamiento).
    /// El token temporal de Meta vence cada 24 h: en cada arranque se toma el de user-secrets, así basta con renovarlo ahí.
    /// </summary>
    private static async Task ConfigurarWhatsAppLibanyAsync(
        IServiceProvider servicios, CatalogoDbContext catalogo, IConfiguration configuracion, ILogger log, CancellationToken ct)
    {
        var phoneNumberId = configuracion["Desarrollo:Libany:WhatsApp:PhoneNumberId"];
        var token = configuracion["Desarrollo:Libany:WhatsApp:AccessToken"];
        if (string.IsNullOrWhiteSpace(phoneNumberId) || string.IsNullOrWhiteSpace(token))
        {
            return;
        }

        var empresa = await catalogo.Empresas.AsNoTracking().FirstOrDefaultAsync(e => e.Codigo == CodigoLibany, ct);
        if (empresa is null)
        {
            return;
        }

        await using var scope = servicios.CreateAsyncScope();
        if (!await scope.ServiceProvider.GetRequiredService<ResolutorEmpresa>().EstablecerParaAdministracionAsync(empresa.Id, ct))
        {
            return;
        }

        var db = scope.ServiceProvider.GetRequiredService<EmpresaDbContext>();
        var protector = scope.ServiceProvider.GetRequiredService<IProtectorSecretos>();
        var apiVersion = configuracion["WhatsApp:ApiVersion"] ?? "v25.0";
        var numero = configuracion["Desarrollo:Libany:WhatsApp:NumeroWhatsApp"];

        var canal = await db.CanalesMensajeria.Include(c => c.Chatbot).FirstOrDefaultAsync(c => c.PhoneNumberId == phoneNumberId, ct);
        if (canal is null)
        {
            var equipo = await db.Equipos.FirstOrDefaultAsync(e => e.Nombre == "Atención al cliente", ct);
            if (equipo is null)
            {
                equipo = new Equipo { Nombre = "Atención al cliente", Descripcion = "Consultas y cobros de clientes." };
                db.Equipos.Add(equipo);
                await db.SaveChangesAsync(ct);
            }

            var bot = new Chatbot
            {
                Nombre = "Atención Librería Any",
                NumeroWhatsApp = numero,
                MensajeBienvenida = "¡Hola! Gracias por escribir a Librería y Variedades Any. ¿En qué te podemos ayudar?",
                MensajeNoEntendido = "No entendí tu mensaje. Elegí una de las opciones o escribí *menu*.",
                MensajeFueraHorario = "Estamos fuera de horario (lunes a viernes de 8:00 a 17:00). Un asesor te responde al iniciar la jornada.",
                HorarioInicio = new TimeOnly(8, 0),
                HorarioFin = new TimeOnly(17, 0),
            };
            bot.Opciones.Add(new ChatbotOpcion
            {
                Orden = 1,
                Titulo = "Horario de atención",
                PalabrasClave = "horario,hora,abierto,abren,cierran",
                Respuesta = "Atendemos de lunes a viernes de 8:00 a 17:00 y sábados de 8:00 a 12:00.",
            });
            bot.Opciones.Add(new ChatbotOpcion
            {
                Orden = 2,
                Titulo = "Consultar mi saldo",
                PalabrasClave = "saldo,deuda,debo,estado de cuenta,pagar,pago",
                Respuesta = "Con gusto revisamos tu saldo.",
                EscalaAAgente = true,
                EquipoDestinoId = equipo.Id,
            });
            bot.Opciones.Add(new ChatbotOpcion
            {
                Orden = 3,
                Titulo = "Hablar con un asesor",
                PalabrasClave = "asesor,agente,persona,humano,ayuda",
                EscalaAAgente = true,
                EquipoDestinoId = equipo.Id,
            });

            canal = new CanalMensajeria { Chatbot = bot, PhoneNumberId = phoneNumberId };
            db.Chatbots.Add(bot);
            db.CanalesMensajeria.Add(canal);
            log.LogInformation("Chatbot de prueba creado para libany con el número {PhoneNumberId}.", phoneNumberId);
        }

        canal.ApiVersion = apiVersion;
        canal.AccessTokenCifrado = protector.Cifrar(token);
        canal.CuentaNegocioId = configuracion["Desarrollo:Libany:WhatsApp:CuentaNegocioId"] ?? canal.CuentaNegocioId;
        await db.SaveChangesAsync(ct);

        if (!await catalogo.EnrutamientosNumero.AnyAsync(r => r.PhoneNumberId == phoneNumberId, ct))
        {
            catalogo.EnrutamientosNumero.Add(new EnrutamientoNumero
            {
                EmpresaId = empresa.Id,
                PhoneNumberId = phoneNumberId,
                NumeroWhatsApp = numero,
                ChatbotId = canal.ChatbotId,
            });
            await catalogo.SaveChangesAsync(ct);
        }
    }
}
