using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo29 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_UserInfo_SignOfUserInfoId",
                table: "TakeLeave");

            migrationBuilder.RenameColumn(
                name: "SignOfUserInfoId",
                table: "TakeLeave",
                newName: "ApprovalPersonId");

            migrationBuilder.RenameIndex(
                name: "IX_TakeLeave_SignOfUserInfoId",
                table: "TakeLeave",
                newName: "IX_TakeLeave_ApprovalPersonId");

            migrationBuilder.CreateTable(
                name: "PaymentApproval",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Total = table.Column<int>(type: "int", nullable: false),
                    SignStatus = table.Column<bool>(type: "bit", nullable: false),
                    SignDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    PaymentStatus = table.Column<bool>(type: "bit", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentApproval", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentApproval_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TravelExpense",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TravelDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    TravelReason = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Traffic = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TrafficCosts = table.Column<int>(type: "int", nullable: false),
                    AccommodationCosts = table.Column<int>(type: "int", nullable: false),
                    FoodCosts = table.Column<int>(type: "int", nullable: false),
                    ParkCosts = table.Column<int>(type: "int", nullable: false),
                    OtherCosts = table.Column<int>(type: "int", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    CooperationUnitId = table.Column<int>(type: "int", nullable: true),
                    PaymentApprovalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TravelExpense", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TravelExpense_CooperationUnit_CooperationUnitId",
                        column: x => x.CooperationUnitId,
                        principalTable: "CooperationUnit",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TravelExpense_PaymentApproval_PaymentApprovalId",
                        column: x => x.PaymentApprovalId,
                        principalTable: "PaymentApproval",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TravelExpense_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InvoiceApply",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseItem = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false),
                    PaymentApprovalId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceApply", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceApply_PaymentApproval_PaymentApprovalId",
                        column: x => x.PaymentApprovalId,
                        principalTable: "PaymentApproval",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceApply_PaymentType_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InvoiceApply_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PaymentType",
                columns: new[] { "Id", "TypeName" },
                values: new object[,]
                {
                    { 1, "管銷成本" },
                    { 2, "專案成本" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceApply_PaymentApprovalId",
                table: "InvoiceApply",
                column: "PaymentApprovalId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceApply_PaymentTypeId",
                table: "InvoiceApply",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceApply_UserInfoId",
                table: "InvoiceApply",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentApproval_ApprovalPersonId",
                table: "PaymentApproval",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelExpense_CooperationUnitId",
                table: "TravelExpense",
                column: "CooperationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelExpense_PaymentApprovalId",
                table: "TravelExpense",
                column: "PaymentApprovalId");

            migrationBuilder.CreateIndex(
                name: "IX_TravelExpense_UserInfoId",
                table: "TravelExpense",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_UserInfo_ApprovalPersonId",
                table: "TakeLeave",
                column: "ApprovalPersonId",
                principalTable: "UserInfo",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_UserInfo_ApprovalPersonId",
                table: "TakeLeave");

            migrationBuilder.DropTable(
                name: "InvoiceApply");

            migrationBuilder.DropTable(
                name: "TravelExpense");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.DropTable(
                name: "PaymentApproval");

            migrationBuilder.RenameColumn(
                name: "ApprovalPersonId",
                table: "TakeLeave",
                newName: "SignOfUserInfoId");

            migrationBuilder.RenameIndex(
                name: "IX_TakeLeave_ApprovalPersonId",
                table: "TakeLeave",
                newName: "IX_TakeLeave_SignOfUserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_UserInfo_SignOfUserInfoId",
                table: "TakeLeave",
                column: "SignOfUserInfoId",
                principalTable: "UserInfo",
                principalColumn: "Id");
        }
    }
}
