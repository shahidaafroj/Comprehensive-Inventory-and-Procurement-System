using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject_R62_GA.Migrations
{
    /// <inheritdoc />
    public partial class M4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 1,
                columns: new[] { "ItemCode", "ItemName", "SubCategoryId" },
                values: new object[] { "Item-101", "Samsung Laptops Small", 2 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 2,
                columns: new[] { "ItemCode", "ItemName", "SubCategoryId" },
                values: new object[] { "Item-102", "Apple Mobile Phone Medium", 1 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 3,
                columns: new[] { "ItemCode", "ItemName", "UnitId" },
                values: new object[] { "Item-103", "HP Pens Large", 5 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 1,
                columns: new[] { "ItemCode", "ItemName", "SubCategoryId" },
                values: new object[] { "ITEM001", "Laptop", 1 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 2,
                columns: new[] { "ItemCode", "ItemName", "SubCategoryId" },
                values: new object[] { "ITEM002", "Smartphone", 2 });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 3,
                columns: new[] { "ItemCode", "ItemName", "UnitId" },
                values: new object[] { "ITEM003", "Shampoo", 3 });
        }
    }
}
