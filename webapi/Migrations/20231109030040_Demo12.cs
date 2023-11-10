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
            migrationBuilder.DropColumn(
                name: "AddMethod",
                table: "TakeLeaveSetting");

            migrationBuilder.DropColumn(
                name: "LeaveMode",
                table: "TakeLeaveSetting");

            migrationBuilder.AddColumn<string>(
                name: "CalculateSign",
                table: "TakeLeaveSetting",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TakeLeaveHourSet",
                table: "TakeLeaveSetting",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TakeLeaveDaysRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Days = table.Column<int>(type: "int", nullable: false),
                    Hours = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    SalaryStandard = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AdvanceLeave = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveDaysRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveDaysRule_TakeLeaveTypeId",
                table: "TakeLeaveDaysRule",
                column: "TakeLeaveTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeaveSetting_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveDaysRuleId",
                principalTable: "TakeLeaveDaysRule",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeaveSetting_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting");

            migrationBuilder.DropTable(
                name: "TakeLeaveDaysRule");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting");

            migrationBuilder.DropColumn(
                name: "CalculateSign",
                table: "TakeLeaveSetting");

            migrationBuilder.DropColumn(
                name: "TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting");

            migrationBuilder.DropColumn(
                name: "TakeLeaveHourSet",
                table: "TakeLeaveSetting");

            migrationBuilder.AddColumn<string>(
                name: "AddMethod",
                table: "TakeLeaveSetting",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LeaveMode",
                table: "TakeLeaveSetting",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true);
        }
    }
}
