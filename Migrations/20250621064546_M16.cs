using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject_R62_GA.Migrations
{
    /// <inheritdoc />
    public partial class M16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RequisitionNumber",
                table: "PurchaseRequisitions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequisitionNumber",
                table: "PurchaseRequisitions");
        }
    }
}
