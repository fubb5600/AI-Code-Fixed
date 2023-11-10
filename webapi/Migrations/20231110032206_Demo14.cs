using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_TakeLeaveType_TakeLeaveTypeId",
                table: "TakeLeave");

            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeaveSetting_TakeLeaveType_TakeLeaveTypeId",
                table: "TakeLeaveSetting");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveTypeId",
                table: "TakeLeaveSetting");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeave_TakeLeaveTypeId",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "TakeLeaveTypeId",
                table: "TakeLeaveSetting");

            migrationBuilder.DropColumn(
                name: "TakeLeaveTypeId",
                table: "TakeLeave");

            migrationBuilder.AlterColumn<int>(
                name: "Hours",
                table: "TakeLeaveDaysRule",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Days",
                table: "TakeLeaveDaysRule",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "TakeLeaveDaysRuleId",
                table: "TakeLeave",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_TakeLeaveDaysRuleId",
                table: "TakeLeave",
                column: "TakeLeaveDaysRuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                table: "TakeLeave",
                column: "TakeLeaveDaysRuleId",
                principalTable: "TakeLeaveDaysRule",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                table: "TakeLeave");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeave_TakeLeaveDaysRuleId",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "TakeLeaveDaysRuleId",
                table: "TakeLeave");

            migrationBuilder.AddColumn<int>(
                name: "TakeLeaveTypeId",
                table: "TakeLeaveSetting",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Hours",
                table: "TakeLeaveDaysRule",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Days",
                table: "TakeLeaveDaysRule",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TakeLeaveTypeId",
                table: "TakeLeave",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveTypeId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveTypeId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeaveSetting_TakeLeaveType_TakeLeaveTypeId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveTypeId",
                principalTable: "TakeLeaveType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
