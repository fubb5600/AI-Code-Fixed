using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Deom33 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SignStatus",
                table: "PaymentApproval",
                newName: "ApprovalStatus");

            migrationBuilder.RenameColumn(
                name: "SignDate",
                table: "PaymentApproval",
                newName: "ApprovalDate");

            migrationBuilder.RenameColumn(
                name: "ExpenseDescription",
                table: "PaymentApproval",
                newName: "FeeApply");

            migrationBuilder.RenameColumn(
                name: "ExpenseItem",
                table: "InvoiceApply",
                newName: "ProductName");

            migrationBuilder.AlterColumn<bool>(
                name: "PaymentStatus",
                table: "PaymentApproval",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalContent",
                table: "PaymentApproval",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovalContent",
                table: "PaymentApproval");

            migrationBuilder.RenameColumn(
                name: "FeeApply",
                table: "PaymentApproval",
                newName: "ExpenseDescription");

            migrationBuilder.RenameColumn(
                name: "ApprovalStatus",
                table: "PaymentApproval",
                newName: "SignStatus");

            migrationBuilder.RenameColumn(
                name: "ApprovalDate",
                table: "PaymentApproval",
                newName: "SignDate");

            migrationBuilder.RenameColumn(
                name: "ProductName",
                table: "InvoiceApply",
                newName: "ExpenseItem");

            migrationBuilder.AlterColumn<bool>(
                name: "PaymentStatus",
                table: "PaymentApproval",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");
        }
    }
}
