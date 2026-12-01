using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KontrolBot.Infrastructure.Persistencia.Migraciones.BaseEmpresa
{
    /// <inheritdoc />
    public partial class BandejaConcurrencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Conversaciones",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Conversaciones");
        }
    }
}
