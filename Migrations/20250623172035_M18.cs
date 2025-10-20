using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject_R62_GA.Migrations
{
    /// <inheritdoc />
    public partial class M18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PurchaseRequisitionId",
                table: "PurchaseOrders",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "PurchaseOrders",
                keyColumn: "PurchaseOrderId",
                keyValue: 1,
                column: "PurchaseRequisitionId",
                value: null);

            migrationBuilder.UpdateData(
                table: "PurchaseOrders",
                keyColumn: "PurchaseOrderId",
                keyValue: 2,
                column: "PurchaseRequisitionId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_PurchaseRequisitionId",
                table: "PurchaseOrders",
                column: "PurchaseRequisitionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseOrders_PurchaseRequisitions_PurchaseRequisitionId",
                table: "PurchaseOrders",
                column: "PurchaseRequisitionId",
                principalTable: "PurchaseRequisitions",
                principalColumn: "PurchaseRequisitionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseOrders_PurchaseRequisitions_PurchaseRequisitionId",
                table: "PurchaseOrders");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseOrders_PurchaseRequisitionId",
                table: "PurchaseOrders");

            migrationBuilder.DropColumn(
                name: "PurchaseRequisitionId",
                table: "PurchaseOrders");
        }
    }
}
