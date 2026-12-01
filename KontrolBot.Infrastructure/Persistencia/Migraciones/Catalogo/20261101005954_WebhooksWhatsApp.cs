using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace KontrolBot.Infrastructure.Persistencia.Migraciones.Catalogo
{
    /// <inheritdoc />
    public partial class WebhooksWhatsApp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EventosWebhook",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Proveedor = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PhoneNumberId = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    Payload = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Intentos = table.Column<int>(type: "integer", nullable: false),
                    RecibidoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProximoIntentoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ProcesadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UltimoError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventosWebhook", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventosWebhook_Estado_ProximoIntentoEn",
                table: "EventosWebhook",
                columns: new[] { "Estado", "ProximoIntentoEn" });

            migrationBuilder.CreateIndex(
                name: "IX_EventosWebhook_RecibidoEn",
                table: "EventosWebhook",
                column: "RecibidoEn");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventosWebhook");
        }
    }
}
