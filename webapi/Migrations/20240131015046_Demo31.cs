using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo31 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExpenseName",
                table: "PaymentApproval",
                newName: "ExpenseDescription");

            migrationBuilder.AddColumn<int>(
                name: "ProjectManagementId",
                table: "PaymentApproval",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiptNumber",
                table: "InvoiceApply",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "InvoiceApply",
                type: "nvarchar(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "ProjectManagement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectManagement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectManagement_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentApproval_ProjectManagementId",
                table: "PaymentApproval",
                column: "ProjectManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectManagement_UserInfoId",
                table: "ProjectManagement",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentApproval_ProjectManagement_ProjectManagementId",
                table: "PaymentApproval",
                column: "ProjectManagementId",
                principalTable: "ProjectManagement",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentApproval_ProjectManagement_ProjectManagementId",
                table: "PaymentApproval");

            migrationBuilder.DropTable(
                name: "ProjectManagement");

            migrationBuilder.DropIndex(
                name: "IX_PaymentApproval_ProjectManagementId",
                table: "PaymentApproval");

            migrationBuilder.DropColumn(
                name: "ProjectManagementId",
                table: "PaymentApproval");

            migrationBuilder.DropColumn(
                name: "ReceiptNumber",
                table: "InvoiceApply");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "InvoiceApply");

            migrationBuilder.RenameColumn(
                name: "ExpenseDescription",
                table: "PaymentApproval",
                newName: "ExpenseName");
        }
    }
}
