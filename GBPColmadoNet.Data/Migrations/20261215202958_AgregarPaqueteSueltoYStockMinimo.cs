using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GBPColmadoNet.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPaqueteSueltoYStockMinimo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductoSueltoId",
                table: "Productos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "StockMinimo",
                table: "Productos",
                type: "decimal(18,3)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Productos_ProductoSueltoId",
                table: "Productos",
                column: "ProductoSueltoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Productos_Productos_ProductoSueltoId",
                table: "Productos",
                column: "ProductoSueltoId",
                principalTable: "Productos",
                principalColumn: "ProductoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Productos_Productos_ProductoSueltoId",
                table: "Productos");

            migrationBuilder.DropIndex(
                name: "IX_Productos_ProductoSueltoId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "ProductoSueltoId",
                table: "Productos");

            migrationBuilder.DropColumn(
                name: "StockMinimo",
                table: "Productos");
        }
    }
}
