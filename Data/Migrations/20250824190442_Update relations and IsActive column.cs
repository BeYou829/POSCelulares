using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POSCelulares.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdaterelationsandIsActivecolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Ventas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Proveedores",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Código",
                table: "Productos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Productos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Empleados",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "DetallesVenta",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Clientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Categorias",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Proveedores");

            migrationBuilder.DropColumn(
                name: "Código",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "DetallesVenta");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Categorias");
        }
    }
}
