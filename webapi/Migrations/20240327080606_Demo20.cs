using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo20 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "Settlement",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "UnUsedHours",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "UsedHours",
                table: "AnnualLeave");

            migrationBuilder.AddColumn<string>(
                name: "Memo",
                table: "AnnualLeaveSpecialAdd",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "AnnualLeave",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "AnnualLeave",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave",
                column: "AnnualLeaveRuleId",
                principalTable: "AnnualLeaveRule",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "Memo",
                table: "AnnualLeaveSpecialAdd");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "AnnualLeave");

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "AnnualLeave",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<float>(
                name: "Settlement",
                table: "AnnualLeave",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "UnUsedHours",
                table: "AnnualLeave",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "UsedHours",
                table: "AnnualLeave",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave",
                column: "AnnualLeaveRuleId",
                principalTable: "AnnualLeaveRule",
                principalColumn: "Id");
        }
    }
}
