using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyStore.Migrations
{
    /// <inheritdoc />
    public partial class m3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Password",
                table: "User",
                newName: "Nombre_Completo");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "User",
                newName: "Correo");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "User",
                newName: "Contraseña");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Product",
                newName: "Precio");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Product",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Product",
                newName: "Descripcion");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Category",
                newName: "Nombre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nombre_Completo",
                table: "User",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "Correo",
                table: "User",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Contraseña",
                table: "User",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "Precio",
                table: "Product",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Product",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "Product",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Category",
                newName: "Name");
        }
    }
}
