using KontrolBot.Api.Errores;
using KontrolBot.Api.Seguridad;
using KontrolBot.Application.Abstracciones;
using KontrolBot.Contracts.Seguridad;
using KontrolBot.Infrastructure;
using KontrolBot.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorReglasNegocio>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActualHttp>();
builder.Services.AddInfraestructura(builder.Configuration);

//----------------------------------------------------------------- Swagger

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "KontrolBot API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Escribe tu token JWT (sin el prefijo 'Bearer')"
    });

    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

});

// ---------------------------------------------------------------- Autenticación (JWT)
var opcionesJwt = OpcionesJwt.Leer(builder.Configuration);
builder.Services.AddSingleton(opcionesJwt);
builder.Services.AddSingleton<IGeneradorTokens, GeneradorTokensJwt>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // conserva "sub", "rol", "permiso" tal como se emiten
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = opcionesJwt.Issuer,
            ValidateAudience = true,
            ValidAudience = opcionesJwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = opcionesJwt.LlaveFirma,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimsKontrol.Nombre,
            RoleClaimType = ClaimsKontrol.Rol,
        };
    });

// Cerrado por defecto: todo endpoint exige sesión salvo los marcados [AllowAnonymous].
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
    .AddPolicy(Politicas.Master, p => p.RequireClaim(ClaimsKontrol.Tipo, TiposSesion.Master))
    .AddPolicy(Politicas.Empresa, p => p.RequireClaim(ClaimsKontrol.Tipo, TiposSesion.Empresa));

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(PoliticasLimite.Acceso, contexto => RateLimitPartition.GetFixedWindowLimiter(
        contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

var app = builder.Build();

await app.Services.InicializarBasesAsync(app.Configuration, app.Environment.IsDevelopment());

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "KontrolBot API v1"));
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<EstablecerEmpresaMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
