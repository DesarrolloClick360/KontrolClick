using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KontrolBot.Infrastructure.Persistencia.Migraciones.BaseEmpresa
{
    /// <inheritdoc />
    public partial class CanalSinSecretosDuplicados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AppSecretCifrado",
                table: "CanalesMensajeria");

            migrationBuilder.DropColumn(
                name: "WebhookVerifyTokenCifrado",
                table: "CanalesMensajeria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AppSecretCifrado",
                table: "CanalesMensajeria",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WebhookVerifyTokenCifrado",
                table: "CanalesMensajeria",
                type: "text",
                nullable: true);
        }
    }
}
