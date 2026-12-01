using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KontrolBot.Infrastructure.Persistencia.Migraciones.BaseEmpresa
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chatbots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    NumeroWhatsApp = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    MensajeBienvenida = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    MensajeFueraHorario = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    MensajeNoEntendido = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    HorarioInicio = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    HorarioFin = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chatbots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Etiquetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Color = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etiquetas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permisos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Modulo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Accion = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Codigo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permisos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistrosAuditoria",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: true),
                    UsuarioNombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    FechaHoraUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Modulo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Accion = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Entidad = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    EntidadId = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Resultado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Observaciones = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DireccionIp = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosAuditoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    EsSistema = table.Column<bool>(type: "boolean", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombres = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Correo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    FotoUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PasswordHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    DebeCambiarPassword = table.Column<bool>(type: "boolean", nullable: false),
                    IntentosFallidos = table.Column<int>(type: "integer", nullable: false),
                    BloqueadoHasta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UltimoAcceso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TokenRecuperacionHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TokenRecuperacionExpira = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EsAgente = table.Column<bool>(type: "boolean", nullable: false),
                    Disponible = table.Column<bool>(type: "boolean", nullable: false),
                    CapacidadMaxima = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CanalesMensajeria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChatbotId = table.Column<int>(type: "integer", nullable: false),
                    Proveedor = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    PhoneNumberId = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    CuentaNegocioId = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    ApiVersion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AccessTokenCifrado = table.Column<string>(type: "text", nullable: true),
                    AppSecretCifrado = table.Column<string>(type: "text", nullable: true),
                    WebhookVerifyTokenCifrado = table.Column<string>(type: "text", nullable: true),
                    UltimaVerificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CanalesMensajeria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CanalesMensajeria_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlantillasMensaje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChatbotId = table.Column<int>(type: "integer", nullable: false),
                    NombrePlantilla = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Idioma = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Categoria = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Encabezado = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Cuerpo = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: false),
                    Pie = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    MotivoRechazo = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantillasMensaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlantillasMensaje_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PoliticasRecordatorio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ChatbotId = table.Column<int>(type: "integer", nullable: false),
                    PorDefecto = table.Column<bool>(type: "boolean", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PoliticasRecordatorio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PoliticasRecordatorio_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RolesPermisos",
                columns: table => new
                {
                    RolId = table.Column<int>(type: "integer", nullable: false),
                    PermisoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolesPermisos", x => new { x.RolId, x.PermisoId });
                    table.ForeignKey(
                        name: "FK_RolesPermisos_Permisos_PermisoId",
                        column: x => x.PermisoId,
                        principalTable: "Permisos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RolesPermisos_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    ResponsableId = table.Column<int>(type: "integer", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipos_Usuarios_ResponsableId",
                        column: x => x.ResponsableId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiraEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RevocadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ReemplazadoPorHash = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IpCreacion = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosPermisos",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    PermisoId = table.Column<int>(type: "integer", nullable: false),
                    Concedido = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosPermisos", x => new { x.UsuarioId, x.PermisoId });
                    table.ForeignKey(
                        name: "FK_UsuariosPermisos_Permisos_PermisoId",
                        column: x => x.PermisoId,
                        principalTable: "Permisos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuariosPermisos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosRoles",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    RolId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosRoles", x => new { x.UsuarioId, x.RolId });
                    table.ForeignKey(
                        name: "FK_UsuariosRoles_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuariosRoles_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Campanas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ChatbotId = table.Column<int>(type: "integer", nullable: false),
                    PlantillaId = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProgramadaPara = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IniciadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TotalDestinatarios = table.Column<int>(type: "integer", nullable: false),
                    Enviados = table.Column<int>(type: "integer", nullable: false),
                    Entregados = table.Column<int>(type: "integer", nullable: false),
                    Leidos = table.Column<int>(type: "integer", nullable: false),
                    Fallidos = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Campanas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Campanas_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Campanas_PlantillasMensaje_PlantillaId",
                        column: x => x.PlantillaId,
                        principalTable: "PlantillasMensaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Pais = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    TipoIdentificacionFiscal = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    IdentificacionFiscal = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    CodigoExterno = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PoliticaRecordatorioId = table.Column<int>(type: "integer", nullable: true),
                    AceptaMensajes = table.Column<bool>(type: "boolean", nullable: false),
                    FechaConsentimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorBot = table.Column<bool>(type: "boolean", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Clientes_PoliticasRecordatorio_PoliticaRecordatorioId",
                        column: x => x.PoliticaRecordatorioId,
                        principalTable: "PoliticasRecordatorio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PasosRecordatorio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PoliticaRecordatorioId = table.Column<int>(type: "integer", nullable: false),
                    DiasRespectoVencimiento = table.Column<int>(type: "integer", nullable: false),
                    PlantillaId = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PasosRecordatorio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PasosRecordatorio_PlantillasMensaje_PlantillaId",
                        column: x => x.PlantillaId,
                        principalTable: "PlantillasMensaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PasosRecordatorio_PoliticasRecordatorio_PoliticaRecordatori~",
                        column: x => x.PoliticaRecordatorioId,
                        principalTable: "PoliticasRecordatorio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatbotOpciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChatbotId = table.Column<int>(type: "integer", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    Titulo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    PalabrasClave = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Respuesta = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EscalaAAgente = table.Column<bool>(type: "boolean", nullable: false),
                    EquipoDestinoId = table.Column<int>(type: "integer", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatbotOpciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatbotOpciones_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatbotOpciones_Equipos_EquipoDestinoId",
                        column: x => x.EquipoDestinoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EstadisticasDiarias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    ChatbotId = table.Column<int>(type: "integer", nullable: true),
                    EquipoId = table.Column<int>(type: "integer", nullable: true),
                    AgenteId = table.Column<int>(type: "integer", nullable: true),
                    ConversacionesIniciadas = table.Column<int>(type: "integer", nullable: false),
                    ResueltasPorBot = table.Column<int>(type: "integer", nullable: false),
                    EscaladasAAgente = table.Column<int>(type: "integer", nullable: false),
                    ConversacionesCerradas = table.Column<int>(type: "integer", nullable: false),
                    MensajesEntrantes = table.Column<int>(type: "integer", nullable: false),
                    MensajesSalientes = table.Column<int>(type: "integer", nullable: false),
                    TicketsCreados = table.Column<int>(type: "integer", nullable: false),
                    TicketsCerrados = table.Column<int>(type: "integer", nullable: false),
                    TiempoPrimeraRespuestaPromedio = table.Column<TimeSpan>(type: "interval", nullable: true),
                    TiempoResolucionPromedio = table.Column<TimeSpan>(type: "interval", nullable: true),
                    VentasCerradas = table.Column<int>(type: "integer", nullable: false),
                    MontoVentas = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadisticasDiarias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EstadisticasDiarias_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstadisticasDiarias_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EstadisticasDiarias_Usuarios_AgenteId",
                        column: x => x.AgenteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Metas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Alcance = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EquipoId = table.Column<int>(type: "integer", nullable: true),
                    AgenteId = table.Column<int>(type: "integer", nullable: true),
                    Metrica = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Periodo = table.Column<DateOnly>(type: "date", nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Metas_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Metas_Usuarios_AgenteId",
                        column: x => x.AgenteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UsuariosEquipos",
                columns: table => new
                {
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    EquipoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuariosEquipos", x => new { x.UsuarioId, x.EquipoId });
                    table.ForeignKey(
                        name: "FK_UsuariosEquipos_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsuariosEquipos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ClientesEtiquetas",
                columns: table => new
                {
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    EtiquetaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesEtiquetas", x => new { x.ClienteId, x.EtiquetaId });
                    table.ForeignKey(
                        name: "FK_ClientesEtiquetas_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClientesEtiquetas_Etiquetas_EtiquetaId",
                        column: x => x.EtiquetaId,
                        principalTable: "Etiquetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conversaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ChatbotId = table.Column<int>(type: "integer", nullable: false),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EquipoId = table.Column<int>(type: "integer", nullable: true),
                    AgenteAsignadoId = table.Column<int>(type: "integer", nullable: true),
                    IniciadaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UltimoMensajeEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UltimoMensajeResumen = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    UltimoMensajeClienteEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    MensajesNoLeidos = table.Column<int>(type: "integer", nullable: false),
                    Notas = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CerradaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CerradaPorId = table.Column<int>(type: "integer", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversaciones_Chatbots_ChatbotId",
                        column: x => x.ChatbotId,
                        principalTable: "Chatbots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversaciones_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversaciones_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversaciones_Usuarios_AgenteAsignadoId",
                        column: x => x.AgenteAsignadoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Conversaciones_Usuarios_CerradaPorId",
                        column: x => x.CerradaPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentosCobro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Serie = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Numero = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Concepto = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    FechaEmision = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaVencimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    MontoOriginal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Saldo = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Origen = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CodigoExterno = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    AnuladoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AnuladoPorId = table.Column<int>(type: "integer", nullable: true),
                    MotivoAnulacion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosCobro", x => x.Id);
                    table.CheckConstraint("CK_DocumentosCobro_Fechas", "\"FechaVencimiento\" >= \"FechaEmision\"");
                    table.CheckConstraint("CK_DocumentosCobro_Monto", "\"MontoOriginal\" > 0");
                    table.CheckConstraint("CK_DocumentosCobro_Saldo", "\"Saldo\" >= 0 AND \"Saldo\" <= \"MontoOriginal\"");
                    table.ForeignKey(
                        name: "FK_DocumentosCobro_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pagos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    FechaPago = table.Column<DateOnly>(type: "date", nullable: false),
                    Moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Metodo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Referencia = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Observaciones = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Origen = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CodigoExterno = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    AnuladoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AnuladoPorId = table.Column<int>(type: "integer", nullable: true),
                    MotivoAnulacion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pagos", x => x.Id);
                    table.CheckConstraint("CK_Pagos_Monto", "\"Monto\" > 0");
                    table.ForeignKey(
                        name: "FK_Pagos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Mensajes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConversacionId = table.Column<int>(type: "integer", nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Direccion = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Remitente = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AgenteId = table.Column<int>(type: "integer", nullable: true),
                    Tipo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Contenido = table.Column<string>(type: "text", nullable: true),
                    MediaUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    MediaMimeType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NombreArchivo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TamanoBytes = table.Column<long>(type: "bigint", nullable: true),
                    Latitud = table.Column<double>(type: "double precision", nullable: true),
                    Longitud = table.Column<double>(type: "double precision", nullable: true),
                    MetadataJson = table.Column<string>(type: "text", nullable: true),
                    PlantillaId = table.Column<int>(type: "integer", nullable: true),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ErrorDetalle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EnviadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EntregadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LeidoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mensajes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mensajes_Conversaciones_ConversacionId",
                        column: x => x.ConversacionId,
                        principalTable: "Conversaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mensajes_PlantillasMensaje_PlantillaId",
                        column: x => x.PlantillaId,
                        principalTable: "PlantillasMensaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mensajes_Usuarios_AgenteId",
                        column: x => x.AgenteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Asunto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    ConversacionId = table.Column<int>(type: "integer", nullable: true),
                    EquipoId = table.Column<int>(type: "integer", nullable: true),
                    AgenteId = table.Column<int>(type: "integer", nullable: true),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Prioridad = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    AsignadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PrimeraRespuestaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CerradoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Resolucion = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EsVenta = table.Column<bool>(type: "boolean", nullable: false),
                    MontoVenta = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Conversaciones_ConversacionId",
                        column: x => x.ConversacionId,
                        principalTable: "Conversaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Usuarios_AgenteId",
                        column: x => x.AgenteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PromesasPago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    DocumentoCobroId = table.Column<int>(type: "integer", nullable: true),
                    ConversacionId = table.Column<int>(type: "integer", nullable: true),
                    FechaCompromiso = table.Column<DateOnly>(type: "date", nullable: false),
                    Moneda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Comentario = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CerradaEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPorId = table.Column<int>(type: "integer", nullable: true),
                    ActualizadoPorId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PromesasPago", x => x.Id);
                    table.CheckConstraint("CK_PromesasPago_Monto", "\"Monto\" > 0");
                    table.ForeignKey(
                        name: "FK_PromesasPago_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromesasPago_Conversaciones_ConversacionId",
                        column: x => x.ConversacionId,
                        principalTable: "Conversaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PromesasPago_DocumentosCobro_DocumentoCobroId",
                        column: x => x.DocumentoCobroId,
                        principalTable: "DocumentosCobro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PagosAplicaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PagoId = table.Column<int>(type: "integer", nullable: false),
                    DocumentoCobroId = table.Column<int>(type: "integer", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    AplicadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagosAplicaciones", x => x.Id);
                    table.CheckConstraint("CK_PagosAplicaciones_Monto", "\"Monto\" > 0");
                    table.ForeignKey(
                        name: "FK_PagosAplicaciones_DocumentosCobro_DocumentoCobroId",
                        column: x => x.DocumentoCobroId,
                        principalTable: "DocumentosCobro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PagosAplicaciones_Pagos_PagoId",
                        column: x => x.PagoId,
                        principalTable: "Pagos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CampanasDestinatarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CampanaId = table.Column<int>(type: "integer", nullable: false),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    VariablesJson = table.Column<string>(type: "jsonb", nullable: true),
                    MensajeId = table.Column<long>(type: "bigint", nullable: true),
                    ErrorDetalle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EnviadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EntregadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LeidoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampanasDestinatarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CampanasDestinatarios_Campanas_CampanaId",
                        column: x => x.CampanaId,
                        principalTable: "Campanas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CampanasDestinatarios_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CampanasDestinatarios_Mensajes_MensajeId",
                        column: x => x.MensajeId,
                        principalTable: "Mensajes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RecordatoriosEnviados",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DocumentoCobroId = table.Column<int>(type: "integer", nullable: false),
                    PasoRecordatorioId = table.Column<int>(type: "integer", nullable: false),
                    MensajeId = table.Column<long>(type: "bigint", nullable: true),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ErrorDetalle = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecordatoriosEnviados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecordatoriosEnviados_DocumentosCobro_DocumentoCobroId",
                        column: x => x.DocumentoCobroId,
                        principalTable: "DocumentosCobro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecordatoriosEnviados_Mensajes_MensajeId",
                        column: x => x.MensajeId,
                        principalTable: "Mensajes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecordatoriosEnviados_PasosRecordatorio_PasoRecordatorioId",
                        column: x => x.PasoRecordatorioId,
                        principalTable: "PasosRecordatorio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TicketsSeguimientos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TicketId = table.Column<int>(type: "integer", nullable: false),
                    UsuarioId = table.Column<int>(type: "integer", nullable: true),
                    Comentario = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    EstadoAnterior = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    EstadoNuevo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketsSeguimientos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TicketsSeguimientos_Tickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "Tickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TicketsSeguimientos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GestionesCobro",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    DocumentoCobroId = table.Column<int>(type: "integer", nullable: true),
                    ConversacionId = table.Column<int>(type: "integer", nullable: true),
                    PromesaPagoId = table.Column<int>(type: "integer", nullable: true),
                    UsuarioId = table.Column<int>(type: "integer", nullable: true),
                    Canal = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Resultado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Comentario = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GestionesCobro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GestionesCobro_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GestionesCobro_Conversaciones_ConversacionId",
                        column: x => x.ConversacionId,
                        principalTable: "Conversaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GestionesCobro_DocumentosCobro_DocumentoCobroId",
                        column: x => x.DocumentoCobroId,
                        principalTable: "DocumentosCobro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GestionesCobro_PromesasPago_PromesaPagoId",
                        column: x => x.PromesaPagoId,
                        principalTable: "PromesasPago",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GestionesCobro_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Campanas_ChatbotId",
                table: "Campanas",
                column: "ChatbotId");

            migrationBuilder.CreateIndex(
                name: "IX_Campanas_Estado_ProgramadaPara",
                table: "Campanas",
                columns: new[] { "Estado", "ProgramadaPara" });

            migrationBuilder.CreateIndex(
                name: "IX_Campanas_PlantillaId",
                table: "Campanas",
                column: "PlantillaId");

            migrationBuilder.CreateIndex(
                name: "IX_CampanasDestinatarios_CampanaId_ClienteId",
                table: "CampanasDestinatarios",
                columns: new[] { "CampanaId", "ClienteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CampanasDestinatarios_ClienteId",
                table: "CampanasDestinatarios",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_CampanasDestinatarios_MensajeId",
                table: "CampanasDestinatarios",
                column: "MensajeId");

            migrationBuilder.CreateIndex(
                name: "IX_CanalesMensajeria_ChatbotId",
                table: "CanalesMensajeria",
                column: "ChatbotId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CanalesMensajeria_PhoneNumberId",
                table: "CanalesMensajeria",
                column: "PhoneNumberId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChatbotOpciones_ChatbotId_Orden",
                table: "ChatbotOpciones",
                columns: new[] { "ChatbotId", "Orden" });

            migrationBuilder.CreateIndex(
                name: "IX_ChatbotOpciones_EquipoDestinoId",
                table: "ChatbotOpciones",
                column: "EquipoDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_Chatbots_NumeroWhatsApp",
                table: "Chatbots",
                column: "NumeroWhatsApp",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CodigoExterno",
                table: "Clientes",
                column: "CodigoExterno",
                unique: true,
                filter: "\"CodigoExterno\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Pais",
                table: "Clientes",
                column: "Pais");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_PoliticaRecordatorioId",
                table: "Clientes",
                column: "PoliticaRecordatorioId");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Telefono",
                table: "Clientes",
                column: "Telefono",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClientesEtiquetas_EtiquetaId",
                table: "ClientesEtiquetas",
                column: "EtiquetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversaciones_AgenteAsignadoId",
                table: "Conversaciones",
                column: "AgenteAsignadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversaciones_CerradaPorId",
                table: "Conversaciones",
                column: "CerradaPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversaciones_ClienteId",
                table: "Conversaciones",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversaciones_EquipoId",
                table: "Conversaciones",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversaciones_Estado_UltimoMensajeEn",
                table: "Conversaciones",
                columns: new[] { "Estado", "UltimoMensajeEn" });

            migrationBuilder.CreateIndex(
                name: "UX_Conversaciones_Abierta",
                table: "Conversaciones",
                columns: new[] { "ChatbotId", "ClienteId" },
                unique: true,
                filter: "\"Estado\" <> 'Cerrada'");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosCobro_ClienteId_Tipo_Serie_Numero",
                table: "DocumentosCobro",
                columns: new[] { "ClienteId", "Tipo", "Serie", "Numero" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosCobro_CodigoExterno",
                table: "DocumentosCobro",
                column: "CodigoExterno",
                unique: true,
                filter: "\"CodigoExterno\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosCobro_Estado_FechaVencimiento",
                table: "DocumentosCobro",
                columns: new[] { "Estado", "FechaVencimiento" });

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_Nombre",
                table: "Equipos",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_ResponsableId",
                table: "Equipos",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_EstadisticasDiarias_AgenteId",
                table: "EstadisticasDiarias",
                column: "AgenteId");

            migrationBuilder.CreateIndex(
                name: "IX_EstadisticasDiarias_ChatbotId",
                table: "EstadisticasDiarias",
                column: "ChatbotId");

            migrationBuilder.CreateIndex(
                name: "IX_EstadisticasDiarias_EquipoId",
                table: "EstadisticasDiarias",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_EstadisticasDiarias_Fecha_ChatbotId_EquipoId_AgenteId",
                table: "EstadisticasDiarias",
                columns: new[] { "Fecha", "ChatbotId", "EquipoId", "AgenteId" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "IX_Etiquetas_Nombre",
                table: "Etiquetas",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GestionesCobro_ClienteId_CreadoEn",
                table: "GestionesCobro",
                columns: new[] { "ClienteId", "CreadoEn" });

            migrationBuilder.CreateIndex(
                name: "IX_GestionesCobro_ConversacionId",
                table: "GestionesCobro",
                column: "ConversacionId");

            migrationBuilder.CreateIndex(
                name: "IX_GestionesCobro_DocumentoCobroId",
                table: "GestionesCobro",
                column: "DocumentoCobroId");

            migrationBuilder.CreateIndex(
                name: "IX_GestionesCobro_PromesaPagoId",
                table: "GestionesCobro",
                column: "PromesaPagoId");

            migrationBuilder.CreateIndex(
                name: "IX_GestionesCobro_UsuarioId",
                table: "GestionesCobro",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Mensajes_AgenteId",
                table: "Mensajes",
                column: "AgenteId");

            migrationBuilder.CreateIndex(
                name: "IX_Mensajes_ConversacionId_CreadoEn",
                table: "Mensajes",
                columns: new[] { "ConversacionId", "CreadoEn" });

            migrationBuilder.CreateIndex(
                name: "IX_Mensajes_ExternalId",
                table: "Mensajes",
                column: "ExternalId",
                unique: true,
                filter: "\"ExternalId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Mensajes_PlantillaId",
                table: "Mensajes",
                column: "PlantillaId");

            migrationBuilder.CreateIndex(
                name: "IX_Metas_AgenteId",
                table: "Metas",
                column: "AgenteId");

            migrationBuilder.CreateIndex(
                name: "IX_Metas_EquipoId",
                table: "Metas",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Metas_Periodo_Alcance_Metrica",
                table: "Metas",
                columns: new[] { "Periodo", "Alcance", "Metrica" });

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_ClienteId_FechaPago",
                table: "Pagos",
                columns: new[] { "ClienteId", "FechaPago" });

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_CodigoExterno",
                table: "Pagos",
                column: "CodigoExterno",
                unique: true,
                filter: "\"CodigoExterno\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PagosAplicaciones_DocumentoCobroId",
                table: "PagosAplicaciones",
                column: "DocumentoCobroId");

            migrationBuilder.CreateIndex(
                name: "IX_PagosAplicaciones_PagoId",
                table: "PagosAplicaciones",
                column: "PagoId");

            migrationBuilder.CreateIndex(
                name: "IX_PasosRecordatorio_PlantillaId",
                table: "PasosRecordatorio",
                column: "PlantillaId");

            migrationBuilder.CreateIndex(
                name: "IX_PasosRecordatorio_PoliticaRecordatorioId_DiasRespectoVencim~",
                table: "PasosRecordatorio",
                columns: new[] { "PoliticaRecordatorioId", "DiasRespectoVencimiento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permisos_Codigo",
                table: "Permisos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permisos_Modulo_Accion",
                table: "Permisos",
                columns: new[] { "Modulo", "Accion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlantillasMensaje_ChatbotId_NombrePlantilla_Idioma",
                table: "PlantillasMensaje",
                columns: new[] { "ChatbotId", "NombrePlantilla", "Idioma" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_PoliticasRecordatorio_PorDefecto",
                table: "PoliticasRecordatorio",
                column: "ChatbotId",
                unique: true,
                filter: "\"PorDefecto\"");

            migrationBuilder.CreateIndex(
                name: "IX_PromesasPago_ClienteId",
                table: "PromesasPago",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_PromesasPago_ConversacionId",
                table: "PromesasPago",
                column: "ConversacionId");

            migrationBuilder.CreateIndex(
                name: "IX_PromesasPago_DocumentoCobroId",
                table: "PromesasPago",
                column: "DocumentoCobroId");

            migrationBuilder.CreateIndex(
                name: "IX_PromesasPago_Estado_FechaCompromiso",
                table: "PromesasPago",
                columns: new[] { "Estado", "FechaCompromiso" });

            migrationBuilder.CreateIndex(
                name: "IX_RecordatoriosEnviados_DocumentoCobroId_PasoRecordatorioId",
                table: "RecordatoriosEnviados",
                columns: new[] { "DocumentoCobroId", "PasoRecordatorioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecordatoriosEnviados_MensajeId",
                table: "RecordatoriosEnviados",
                column: "MensajeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordatoriosEnviados_PasoRecordatorioId",
                table: "RecordatoriosEnviados",
                column: "PasoRecordatorioId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UsuarioId",
                table: "RefreshTokens",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAuditoria_FechaHoraUtc",
                table: "RegistrosAuditoria",
                column: "FechaHoraUtc");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAuditoria_UsuarioId_FechaHoraUtc",
                table: "RegistrosAuditoria",
                columns: new[] { "UsuarioId", "FechaHoraUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Nombre",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolesPermisos_PermisoId",
                table: "RolesPermisos",
                column: "PermisoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_AgenteId",
                table: "Tickets",
                column: "AgenteId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ClienteId",
                table: "Tickets",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_ConversacionId",
                table: "Tickets",
                column: "ConversacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_EquipoId",
                table: "Tickets",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_Estado_Prioridad",
                table: "Tickets",
                columns: new[] { "Estado", "Prioridad" });

            migrationBuilder.CreateIndex(
                name: "IX_TicketsSeguimientos_TicketId_Fecha",
                table: "TicketsSeguimientos",
                columns: new[] { "TicketId", "Fecha" });

            migrationBuilder.CreateIndex(
                name: "IX_TicketsSeguimientos_UsuarioId",
                table: "TicketsSeguimientos",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosEquipos_EquipoId",
                table: "UsuariosEquipos",
                column: "EquipoId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosPermisos_PermisoId",
                table: "UsuariosPermisos",
                column: "PermisoId");

            migrationBuilder.CreateIndex(
                name: "IX_UsuariosRoles_RolId",
                table: "UsuariosRoles",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampanasDestinatarios");

            migrationBuilder.DropTable(
                name: "CanalesMensajeria");

            migrationBuilder.DropTable(
                name: "ChatbotOpciones");

            migrationBuilder.DropTable(
                name: "ClientesEtiquetas");

            migrationBuilder.DropTable(
                name: "EstadisticasDiarias");

            migrationBuilder.DropTable(
                name: "GestionesCobro");

            migrationBuilder.DropTable(
                name: "Metas");

            migrationBuilder.DropTable(
                name: "PagosAplicaciones");

            migrationBuilder.DropTable(
                name: "RecordatoriosEnviados");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RegistrosAuditoria");

            migrationBuilder.DropTable(
                name: "RolesPermisos");

            migrationBuilder.DropTable(
                name: "TicketsSeguimientos");

            migrationBuilder.DropTable(
                name: "UsuariosEquipos");

            migrationBuilder.DropTable(
                name: "UsuariosPermisos");

            migrationBuilder.DropTable(
                name: "UsuariosRoles");

            migrationBuilder.DropTable(
                name: "Campanas");

            migrationBuilder.DropTable(
                name: "Etiquetas");

            migrationBuilder.DropTable(
                name: "PromesasPago");

            migrationBuilder.DropTable(
                name: "Pagos");

            migrationBuilder.DropTable(
                name: "Mensajes");

            migrationBuilder.DropTable(
                name: "PasosRecordatorio");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Permisos");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "DocumentosCobro");

            migrationBuilder.DropTable(
                name: "PlantillasMensaje");

            migrationBuilder.DropTable(
                name: "Conversaciones");

            migrationBuilder.DropTable(
                name: "Clientes");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "PoliticasRecordatorio");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Chatbots");
        }
    }
}
