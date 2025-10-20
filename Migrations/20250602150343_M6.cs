using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject_R62_GA.Migrations
{
    /// <inheritdoc />
    public partial class M6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Aisles",
                keyColumn: "AisleId",
                keyValue: 1,
                column: "AisleName",
                value: "A-01");

            migrationBuilder.UpdateData(
                table: "Aisles",
                keyColumn: "AisleId",
                keyValue: 2,
                column: "AisleName",
                value: "A-02");

            migrationBuilder.InsertData(
                table: "LocationComponents",
                columns: new[] { "LocationComponentId", "AisleId", "BinId", "Location", "RackId", "ShelfId", "WarehouseId", "ZoneId" },
                values: new object[,]
                {
                    { 1, 1, 2, "A-01 > Z-01 > R-01 > S-1A > Bin-002", 1, 1, 1, 1 },
                    { 2, 2, 1, "A-02 > Z-02 > R-02 > S-1B > Bin-001", 2, 2, 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "Requisitions",
                columns: new[] { "RequisitionId", "EmployeeId", "Remarks", "RequisitionDate", "RequisitionNumber", "Status" },
                values: new object[,]
                {
                    { 1, 1, "Requisition for new laptops and phones", new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "REQ-20250506-0001", "Pending" },
                    { 2, 2, "Stationery supplies for office", new DateTime(2025, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "REQ-20250506-0002", "Pending" }
                });

            migrationBuilder.InsertData(
                table: "RequisitionItems",
                columns: new[] { "RequisitionItemId", "IsFullyIssued", "ItemId", "QuantityIssued", "QuantityRequested", "Remarks", "RequisitionId", "UnitId" },
                values: new object[,]
                {
                    { 1, false, 1, 0m, 15m, "For new HR staff", 1, 5 },
                    { 2, false, 2, 0m, 20m, "For departmental heads", 1, 5 },
                    { 3, false, 3, 0m, 12m, "For administrative usage", 2, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "LocationComponents",
                keyColumn: "LocationComponentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LocationComponents",
                keyColumn: "LocationComponentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RequisitionItems",
                keyColumn: "RequisitionItemId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RequisitionItems",
                keyColumn: "RequisitionItemId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RequisitionItems",
                keyColumn: "RequisitionItemId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Requisitions",
                keyColumn: "RequisitionId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Requisitions",
                keyColumn: "RequisitionId",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Aisles",
                keyColumn: "AisleId",
                keyValue: 1,
                column: "AisleName",
                value: "Aisle A");

            migrationBuilder.UpdateData(
                table: "Aisles",
                keyColumn: "AisleId",
                keyValue: 2,
                column: "AisleName",
                value: "Aisle B");
        }
    }
}
