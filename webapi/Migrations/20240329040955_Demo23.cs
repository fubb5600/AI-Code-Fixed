using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo23 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Settlement",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "AnnualLeave",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave",
                column: "AnnualLeaveRuleId",
                principalTable: "AnnualLeaveRule",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "Settlement");

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "AnnualLeave",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave",
                column: "AnnualLeaveRuleId",
                principalTable: "AnnualLeaveRule",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
