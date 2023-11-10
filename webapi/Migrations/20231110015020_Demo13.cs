using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "TakeLeaveSetting");

            migrationBuilder.AlterColumn<float>(
                name: "TakeLeaveHourSet",
                table: "TakeLeaveSetting",
                type: "real",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Hours",
                table: "TakeLeaveDaysRule",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "TotalHours",
                table: "TakeLeave",
                type: "real",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                column: "AnnualLeaveRuleId",
                principalTable: "AnnualLeaveRule",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "TakeLeaveSetting");

            migrationBuilder.AlterColumn<decimal>(
                name: "TakeLeaveHourSet",
                table: "TakeLeaveSetting",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Hours",
                table: "TakeLeaveDaysRule",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalHours",
                table: "TakeLeave",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                column: "AnnualLeaveRuleId",
                principalTable: "AnnualLeaveRule",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
