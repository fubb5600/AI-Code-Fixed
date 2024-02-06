using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo35 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InvoiceApply");

            migrationBuilder.DropTable(
                name: "TravelExpense");

            migrationBuilder.DropTable(
                name: "PaymentApproval");

            migrationBuilder.CreateTable(
                name: "FeeApplyApproval",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeApplyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Total = table.Column<int>(type: "int", nullable: false),
                    ApprovalStatus = table.Column<bool>(type: "bit", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ApprovalContent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentStatus = table.Column<bool>(type: "bit", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true),
                    ProjectManagementId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeApplyApproval", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeApplyApproval_ProjectManagement_ProjectManagementId",
                        column: x => x.ProjectManagementId,
                        principalTable: "ProjectManagement",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeApplyApproval_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FeeApply",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false),
                    FeeApplyApprovalId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeApply", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeApply_FeeApplyApproval_FeeApplyApprovalId",
                        column: x => x.FeeApplyApprovalId,
                        principalTable: "FeeApplyApproval",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeApply_PaymentType_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeApply_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FeeApply_FeeApplyApprovalId",
                table: "FeeApply",
                column: "FeeApplyApprovalId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApply_PaymentTypeId",
                table: "FeeApply",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApply_UserInfoId",
                table: "FeeApply",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApplyApproval_ApprovalPersonId",
                table: "FeeApplyApproval",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApplyApproval_ProjectManagementId",
                table: "FeeApplyApproval",
                column: "ProjectManagementId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeeApply");

            migrationBuilder.DropTable(
                name: "FeeApplyApproval");

            migrationBuilder.CreateTable(
                name: "PaymentApproval",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true),
                    ProjectManagementId = table.Column<int>(type: "int", nullable: true),
                    ApprovalContent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ApprovalStatus = table.Column<bool>(type: "bit", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    FeeApply = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PaymentStatus = table.Column<bool>(type: "bit", nullable: true),
                    Total = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentApproval", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentApproval_ProjectManagement_ProjectManagementId",
                        column: x => x.ProjectManagementId,
                        principalTable: "ProjectManagement",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentApproval_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InvoiceApply",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentApprovalId = table.Column<int>(type: "int", nullable: true),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Price = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvoiceApply", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvoiceApply_PaymentApproval_PaymentApprovalId",
                        column: x => x.PaymentApprovalId,
                        principalTable: "PaymentApproval",
                        principalColumn: "Id");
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

            migrationBuilder.CreateTable(
                name: "TravelExpense",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CooperationUnitId = table.Column<int>(type: "int", nullable: true),
                    PaymentApprovalId = table.Column<int>(type: "int", nullable: true),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    AccommodationCosts = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    FoodCosts = table.Column<int>(type: "int", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    OtherCosts = table.Column<int>(type: "int", nullable: true),
                    ParkCosts = table.Column<int>(type: "int", nullable: true),
                    Traffic = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TrafficCosts = table.Column<int>(type: "int", nullable: true),
                    TravelDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    TravelReason = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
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
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TravelExpense_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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
                name: "IX_PaymentApproval_ProjectManagementId",
                table: "PaymentApproval",
                column: "ProjectManagementId");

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
        }
    }
}
