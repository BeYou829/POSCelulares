using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POSCelulares.Data.Migrations
{
    /// <inheritdoc />
    public partial class Redesignproductoentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Stock",
                table: "Productos",
                newName: "Estado");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Productos",
                newName: "SKU");

            migrationBuilder.RenameColumn(
                name: "Código",
                table: "Productos",
                newName: "Modelo");

            migrationBuilder.AddColumn<string>(
                name: "Marca",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Marca",
                table: "Productos");

            migrationBuilder.RenameColumn(
                name: "SKU",
                table: "Productos",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "Modelo",
                table: "Productos",
                newName: "Código");

            migrationBuilder.RenameColumn(
                name: "Estado",
                table: "Productos",
                newName: "Stock");
        }
    }
}
