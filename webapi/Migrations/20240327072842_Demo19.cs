using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo19 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualLeave_AnnualLeaveRule_AnnualLeaveRuleId",
                table: "AnnualLeave");

            migrationBuilder.RenameColumn(
                name: "DefaultAnnualLeaveDays",
                table: "UserInfo",
                newName: "DefaultSeniority");

            migrationBuilder.AlterColumn<int>(
                name: "AnnualLeaveRuleId",
                table: "AnnualLeave",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "AnnualLeaveSpecialAdd",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveDays = table.Column<int>(type: "int", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualLeaveSpecialAdd", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnnualLeaveSpecialAdd_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AnnualLeaveSpecialAdd_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeaveSpecialAdd_ApprovalPersonId",
                table: "AnnualLeaveSpecialAdd",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeaveSpecialAdd_UserInfoId",
                table: "AnnualLeaveSpecialAdd",
                column: "UserInfoId");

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

            migrationBuilder.DropTable(
                name: "AnnualLeaveSpecialAdd");

            migrationBuilder.RenameColumn(
                name: "DefaultSeniority",
                table: "UserInfo",
                newName: "DefaultAnnualLeaveDays");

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
