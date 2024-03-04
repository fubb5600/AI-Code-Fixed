using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Expenses",
                table: "CompanyBenefits");

            migrationBuilder.RenameColumn(
                name: "Income",
                table: "CompanyBenefits",
                newName: "Price");

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                table: "CompanyBenefits",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "CompanyBenefits");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "CompanyBenefits",
                newName: "Income");

            migrationBuilder.AddColumn<int>(
                name: "Expenses",
                table: "CompanyBenefits",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
