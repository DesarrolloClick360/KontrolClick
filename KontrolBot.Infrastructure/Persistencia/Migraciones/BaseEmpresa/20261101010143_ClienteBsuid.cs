using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KontrolBot.Infrastructure.Persistencia.Migraciones.BaseEmpresa
{
    /// <inheritdoc />
    public partial class ClienteBsuid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_Telefono",
                table: "Clientes");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Clientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "IdentificadorWhatsApp",
                table: "Clientes",
                type: "character varying(140)",
                maxLength: 140,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_IdentificadorWhatsApp",
                table: "Clientes",
                column: "IdentificadorWhatsApp",
                unique: true,
                filter: "\"IdentificadorWhatsApp\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Telefono",
                table: "Clientes",
                column: "Telefono",
                unique: true,
                filter: "\"Telefono\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clientes_IdentificacionWhatsApp",
                table: "Clientes",
                sql: "\"Telefono\" IS NOT NULL OR \"IdentificadorWhatsApp\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_IdentificadorWhatsApp",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_Telefono",
                table: "Clientes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clientes_IdentificacionWhatsApp",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "IdentificadorWhatsApp",
                table: "Clientes");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Clientes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Telefono",
                table: "Clientes",
                column: "Telefono",
                unique: true);
        }
    }
}
