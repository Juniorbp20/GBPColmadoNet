using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GBPColmadoNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarComprobantesFiscales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NCF",
                table: "Ventas",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NcfVence",
                table: "Ventas",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RazonSocial",
                table: "Ventas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RncCliente",
                table: "Ventas",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SecuenciasNcf",
                columns: table => new
                {
                    SecuenciaNcfId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Desde = table.Column<long>(type: "bigint", nullable: false),
                    Hasta = table.Column<long>(type: "bigint", nullable: false),
                    Siguiente = table.Column<long>(type: "bigint", nullable: false),
                    Vence = table.Column<DateTime>(type: "date", nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SecuenciasNcf", x => x.SecuenciaNcfId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ventas_NCF",
                table: "Ventas",
                column: "NCF",
                unique: true,
                filter: "[NCF] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SecuenciasNcf");

            migrationBuilder.DropIndex(
                name: "IX_Ventas_NCF",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "NCF",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "NcfVence",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "RazonSocial",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "RncCliente",
                table: "Ventas");
        }
    }
}
