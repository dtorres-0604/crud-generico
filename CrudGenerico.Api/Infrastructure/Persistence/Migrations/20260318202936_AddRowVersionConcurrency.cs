using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudGenerico.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRowVersionConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "DTSupervisor",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "DTSucursal",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "DTProveedor",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "DTProducto",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "DTCategoria",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "DTSupervisor");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "DTSucursal");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "DTProveedor");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "DTProducto");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "DTCategoria");
        }
    }
}
