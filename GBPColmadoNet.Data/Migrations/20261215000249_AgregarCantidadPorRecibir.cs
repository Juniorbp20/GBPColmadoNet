using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GBPColmadoNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCantidadPorRecibir : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CantidadPorRecibir",
                table: "Productos",
                type: "decimal(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaPorRecibir",
                table: "Productos",
                type: "datetime",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CantidadPorRecibir",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "FechaPorRecibir",
                table: "Productos");
        }
    }
}
