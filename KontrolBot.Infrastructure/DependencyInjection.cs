using KontrolBot.Application.Abstracciones;
using KontrolBot.Application.Administracion;
using KontrolBot.Application.Autenticacion;
using KontrolBot.Application.Conversaciones;
using KontrolBot.Application.Mensajeria;
using KontrolBot.Application.Plataforma;
using KontrolBot.Infrastructure.Administracion;
using KontrolBot.Infrastructure.Autenticacion;
using KontrolBot.Infrastructure.Conversaciones;
using KontrolBot.Infrastructure.Multiempresa;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa;
using KontrolBot.Infrastructure.Persistencia.Catalogo;
using KontrolBot.Infrastructure.Persistencia.Comun;
using KontrolBot.Infrastructure.Plataforma;
using KontrolBot.Infrastructure.Seguridad;
using KontrolBot.Infrastructure.WhatsApp;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KontrolBot.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Requiere que la Api registre IUsuarioActual e IGeneradorTokens.</summary>
    public static IServiceCollection AddInfraestructura(this IServiceCollection services, IConfiguration configuracion)
    {
        services.AddSingleton(TimeProvider.System);

        // Llaves de Data Protection: sin ruta configurada se usa la del perfil de Windows (solo para desarrollo).
        var proteccion = services.AddDataProtection().SetApplicationName("KontrolBot");
        var rutaLlaves = configuracion["DataProtection:RutaLlaves"];
        if (!string.IsNullOrWhiteSpace(rutaLlaves))
        {
            proteccion.PersistKeysToFileSystem(new DirectoryInfo(rutaLlaves));
        }

        services.AddSingleton<IProtectorSecretos, ProtectorSecretos>();

        var cadenaCatalogo = configuracion.GetConnectionString("Catalogo");
        if (string.IsNullOrWhiteSpace(cadenaCatalogo))
        {
            throw new InvalidOperationException("Falta ConnectionStrings:Catalogo (configurala con dotnet user-secrets).");
        }

        services.AddDbContext<CatalogoDbContext>((sp, opciones) => opciones
            .UseNpgsql(cadenaCatalogo)
            .AddInterceptors(new MarcaAuditoriaInterceptor(sp.GetRequiredService<TimeProvider>(), null)));

        services.AddScoped<ContextoEmpresa>();
        services.AddScoped<IContextoEmpresa>(sp => sp.GetRequiredService<ContextoEmpresa>());
        services.AddScoped<ResolutorEmpresa>();
        services.AddScoped(sp => new MarcaAuditoriaInterceptor(
            sp.GetRequiredService<TimeProvider>(),
            sp.GetRequiredService<IUsuarioActual>()));

        // La base de la empresa se abre con la cadena del ContextoEmpresa; si no hay empresa establecida, falla.
        services.AddScoped(sp =>
        {
            var contexto = sp.GetRequiredService<ContextoEmpresa>();
            var opciones = new DbContextOptionsBuilder<EmpresaDbContext>()
                .UseNpgsql(contexto.ConnectionString)
                .AddInterceptors(sp.GetRequiredService<MarcaAuditoriaInterceptor>())
                .UseLoggerFactory(sp.GetRequiredService<ILoggerFactory>())
                .Options;
            return new EmpresaDbContext(opciones);
        });

        services.AddScoped<IServicioAutenticacion, ServicioAutenticacion>();
        services.AddScoped<ServicioEmpresas>();
        services.AddScoped<IServicioEmpresas>(sp => sp.GetRequiredService<ServicioEmpresas>());
        services.AddScoped<IServicioUsuarios, ServicioUsuarios>();
        services.AddScoped<IServicioRoles, ServicioRoles>();
        services.AddScoped<IServicioBandeja, ServicioBandeja>();

        // WhatsApp (Meta Cloud API): recepción en bandeja + procesamiento en segundo plano.
        services.AddSingleton<ColaWebhooks>();
        services.AddScoped<IReceptorWebhooks, ReceptorWebhooks>();
        services.AddScoped<ProcesadorMensajes>();
        services.AddHttpClient<ClienteWhatsApp>(cliente =>
        {
            cliente.BaseAddress = new Uri((configuracion["WhatsApp:UrlBase"] ?? "https://graph.facebook.com").TrimEnd('/') + "/");
            cliente.Timeout = TimeSpan.FromSeconds(20);
        });
        services.AddHostedService<ProcesadorWebhooks>();

        return services;
    }
}
