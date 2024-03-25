using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                table: "TakeLeave");

            migrationBuilder.DropTable(
                name: "TakeLeaveSetting");

            migrationBuilder.DropTable(
                name: "TakeLeaveDaysRule");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeave_TakeLeaveDaysRuleId",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "SignStatus",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "TakeLeaveDaysRuleId",
                table: "TakeLeave");

            migrationBuilder.AlterColumn<string>(
                name: "Memo",
                table: "TakeLeave",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalContent",
                table: "TakeLeave",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "TakeLeave",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ApprovalStatus",
                table: "TakeLeave",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TakeLeaveTypeId",
                table: "TakeLeave",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_TakeLeaveTypeId",
                table: "TakeLeave",
                column: "TakeLeaveTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_TakeLeaveType_TakeLeaveTypeId",
                table: "TakeLeave",
                column: "TakeLeaveTypeId",
                principalTable: "TakeLeaveType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_TakeLeaveType_TakeLeaveTypeId",
                table: "TakeLeave");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeave_TakeLeaveTypeId",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalContent",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "TakeLeaveTypeId",
                table: "TakeLeave");

            migrationBuilder.AlterColumn<string>(
                name: "Memo",
                table: "TakeLeave",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SignStatus",
                table: "TakeLeave",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TakeLeaveDaysRuleId",
                table: "TakeLeave",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TakeLeaveDaysRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    AdvanceLeave = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    Days = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Hours = table.Column<int>(type: "int", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    SalaryStandard = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveDaysRule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeaveDaysRule_TakeLeaveType_TakeLeaveTypeId",
                        column: x => x.TakeLeaveTypeId,
                        principalTable: "TakeLeaveType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TakeLeaveSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnualLeaveRuleId = table.Column<int>(type: "int", nullable: true),
                    LeaveSetterId = table.Column<int>(type: "int", nullable: true),
                    TakeLeaveDaysRuleId = table.Column<int>(type: "int", nullable: true),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    CalculateSign = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    RestDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    RestDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    TakeLeaveHourSet = table.Column<float>(type: "real", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                        column: x => x.AnnualLeaveRuleId,
                        principalTable: "AnnualLeaveRule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                        column: x => x.TakeLeaveDaysRuleId,
                        principalTable: "TakeLeaveDaysRule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_UserInfo_LeaveSetterId",
                        column: x => x.LeaveSetterId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_TakeLeaveDaysRuleId",
                table: "TakeLeave",
                column: "TakeLeaveDaysRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveDaysRule_TakeLeaveTypeId",
                table: "TakeLeaveDaysRule",
                column: "TakeLeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                column: "AnnualLeaveRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_LeaveSetterId",
                table: "TakeLeaveSetting",
                column: "LeaveSetterId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveDaysRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_UserInfoId",
                table: "TakeLeaveSetting",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                table: "TakeLeave",
                column: "TakeLeaveDaysRuleId",
                principalTable: "TakeLeaveDaysRule",
                principalColumn: "Id");
        }
    }
}
