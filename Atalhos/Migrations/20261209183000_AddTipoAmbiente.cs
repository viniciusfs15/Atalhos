using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Atalhos.Migrations
{
    /// <inheritdoc />
    public partial class AddTipoAmbiente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TipoAmbiente",
                table: "Ambientes",
                type: "TEXT",
                nullable: false,
                defaultValue: "Padrao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoAmbiente",
                table: "Ambientes");
        }
    }
}
