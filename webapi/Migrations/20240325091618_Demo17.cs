using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnnualLeave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnualLeaveYears = table.Column<int>(type: "int", nullable: false),
                    SettlementDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    SettlementDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    AnnualLeaveDays = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveHours = table.Column<int>(type: "int", nullable: false),
                    UsedHours = table.Column<float>(type: "real", nullable: false),
                    UnUsedHours = table.Column<float>(type: "real", nullable: false),
                    Settlement = table.Column<float>(type: "real", nullable: false),
                    ApprovalStatus = table.Column<bool>(type: "bit", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ApprovalContent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true),
                    AnnualLeaveRuleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualLeave", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                        column: x => x.AnnualLeaveRuleId,
                        principalTable: "AnnualLeaveRule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnnualLeave_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnnualLeave_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeave_AnnualLeaveRuleId",
                table: "AnnualLeave",
                column: "AnnualLeaveRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeave_ApprovalPersonId",
                table: "AnnualLeave",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeave_UserInfoId",
                table: "AnnualLeave",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnnualLeave");
        }
    }
}
