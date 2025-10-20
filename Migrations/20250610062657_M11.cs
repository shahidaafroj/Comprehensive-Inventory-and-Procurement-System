using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject_R62_GA.Migrations
{
    /// <inheritdoc />
    public partial class M11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "CurrencyId", "Description", "ExchangeRate", "IsBaseCurrency", "NameOfCurrency", "Remarks", "SymbolOfCurrency" },
                values: new object[,]
                {
                    { 1, "Base Currency", 1.0, true, "USD", "", "$" },
                    { 2, null, 122.0, false, "BDT", null, "tk" },
                    { 3, null, 7.29, false, "Yuan", null, "CN¥" },
                    { 4, null, 143.96000000000001, false, "YEN", null, "¥" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "CurrencyId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "CurrencyId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "CurrencyId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "CurrencyId",
                keyValue: 4);
        }
    }
}
