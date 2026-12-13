using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineTicket.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexDetalleVentaAsiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Antes de crear el índice único, se eliminan posibles duplicados que ya
            // existan en ambientes con datos previos (se conserva el detalle más antiguo
            // de cada par Función/Asiento y se remueven los duplicados más recientes).
            migrationBuilder.Sql(@"
                ;WITH Duplicados AS (
                    SELECT IdDetalle,
                           ROW_NUMBER() OVER (PARTITION BY IdFuncion, IdAsiento ORDER BY IdDetalle) AS Fila
                    FROM DetalleVenta
                )
                DELETE FROM Duplicados WHERE Fila > 1;
            ");

            migrationBuilder.DropIndex(
                name: "IX_DetalleVenta_IdFuncion",
                table: "DetalleVenta");

            migrationBuilder.CreateIndex(
                name: "UQ_DetalleVenta_Funcion_Asiento",
                table: "DetalleVenta",
                columns: new[] { "IdFuncion", "IdAsiento" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_DetalleVenta_Funcion_Asiento",
                table: "DetalleVenta");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVenta_IdFuncion",
                table: "DetalleVenta",
                column: "IdFuncion");
        }
    }
}
