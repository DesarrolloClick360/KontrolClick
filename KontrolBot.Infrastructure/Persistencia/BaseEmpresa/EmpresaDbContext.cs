using KontrolBot.Domain.Entities.Auditoria;
using KontrolBot.Domain.Entities.Campanas;
using KontrolBot.Domain.Entities.Cartera;
using KontrolBot.Domain.Entities.Chatbots;
using KontrolBot.Domain.Entities.Clientes;
using KontrolBot.Domain.Entities.Conversaciones;
using KontrolBot.Domain.Entities.Metricas;
using KontrolBot.Domain.Entities.Organizacion;
using KontrolBot.Domain.Entities.Seguridad;
using KontrolBot.Domain.Entities.Tickets;
using KontrolBot.Infrastructure.Persistencia.BaseEmpresa.Configuraciones;
using KontrolBot.Infrastructure.Persistencia.Comun;
using Microsoft.EntityFrameworkCore;

namespace KontrolBot.Infrastructure.Persistencia.BaseEmpresa;

/// <summary>Base propia de cada empresa. Se abre solo con una empresa establecida en el ContextoEmpresa.</summary>
public sealed class EmpresaDbContext(DbContextOptions<EmpresaDbContext> opciones) : DbContext(opciones)
{
    // Seguridad y organización
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Permiso> Permisos => Set<Permiso>();
    public DbSet<UsuarioRol> UsuariosRoles => Set<UsuarioRol>();
    public DbSet<RolPermiso> RolesPermisos => Set<RolPermiso>();
    public DbSet<UsuarioPermiso> UsuariosPermisos => Set<UsuarioPermiso>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<UsuarioEquipo> UsuariosEquipos => Set<UsuarioEquipo>();

    // Chatbots y mensajería
    public DbSet<Chatbot> Chatbots => Set<Chatbot>();
    public DbSet<ChatbotOpcion> ChatbotOpciones => Set<ChatbotOpcion>();
    public DbSet<CanalMensajeria> CanalesMensajeria => Set<CanalMensajeria>();
    public DbSet<Conversacion> Conversaciones => Set<Conversacion>();
    public DbSet<Mensaje> Mensajes => Set<Mensaje>();
    public DbSet<PlantillaMensaje> PlantillasMensaje => Set<PlantillaMensaje>();
    public DbSet<Campana> Campanas => Set<Campana>();
    public DbSet<CampanaDestinatario> CampanasDestinatarios => Set<CampanaDestinatario>();

    // Clientes y tickets
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();
    public DbSet<ClienteEtiqueta> ClientesEtiquetas => Set<ClienteEtiqueta>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketSeguimiento> TicketsSeguimientos => Set<TicketSeguimiento>();

    // Cartera
    public DbSet<DocumentoCobro> DocumentosCobro => Set<DocumentoCobro>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<PagoAplicacion> PagosAplicaciones => Set<PagoAplicacion>();
    public DbSet<PromesaPago> PromesasPago => Set<PromesaPago>();
    public DbSet<GestionCobro> GestionesCobro => Set<GestionCobro>();
    public DbSet<PoliticaRecordatorio> PoliticasRecordatorio => Set<PoliticaRecordatorio>();
    public DbSet<PasoRecordatorio> PasosRecordatorio => Set<PasoRecordatorio>();
    public DbSet<RecordatorioEnviado> RecordatoriosEnviados => Set<RecordatorioEnviado>();

    // Métricas y auditoría
    public DbSet<EstadisticaDiaria> EstadisticasDiarias => Set<EstadisticaDiaria>();
    public DbSet<Meta> Metas => Set<Meta>();
    public DbSet<RegistroAuditoria> RegistrosAuditoria => Set<RegistroAuditoria>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        ConvencionesModelo.Aplicar(configurationBuilder);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(EmpresaDbContext).Assembly,
            t => t.Namespace?.StartsWith(typeof(UsuarioConfiguracion).Namespace!, StringComparison.Ordinal) == true);
        ConvencionesModelo.Finalizar(modelBuilder);
    }
}
