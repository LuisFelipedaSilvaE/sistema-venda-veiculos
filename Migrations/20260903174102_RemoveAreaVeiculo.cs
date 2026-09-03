using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaVendaVeiculos.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAreaVeiculo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "area",
                table: "veiculo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "area",
                table: "veiculo",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
