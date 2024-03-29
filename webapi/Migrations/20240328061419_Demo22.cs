using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo22 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnualLeave_UserInfo_ApprovalPersonId",
                table: "AnnualLeave");

            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_AnnualLeave_AnnualLeaveId",
                table: "TakeLeave");

            migrationBuilder.DropTable(
                name: "AnnualLeaveSpecialAdd");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeave_AnnualLeaveId",
                table: "TakeLeave");

            migrationBuilder.DropIndex(
                name: "IX_AnnualLeave_ApprovalPersonId",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "AnnualLeaveId",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalContent",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalPersonId",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "AnnualLeave");

            migrationBuilder.AddColumn<string>(
                name: "Memo",
                table: "AnnualLeave",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "AnnualLeave",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Settlement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SettlementHour = table.Column<int>(type: "int", nullable: false),
                    SettlementAmount = table.Column<int>(type: "int", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settlement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Settlement_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Settlement_UserInfoId",
                table: "Settlement",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Settlement");

            migrationBuilder.DropColumn(
                name: "Memo",
                table: "AnnualLeave");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "AnnualLeave");

            migrationBuilder.AddColumn<int>(
                name: "AnnualLeaveId",
                table: "TakeLeave",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovalContent",
                table: "AnnualLeave",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "AnnualLeave",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalPersonId",
                table: "AnnualLeave",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ApprovalStatus",
                table: "AnnualLeave",
                type: "bit",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnnualLeaveSpecialAdd",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveDays = table.Column<int>(type: "int", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false)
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
                name: "IX_TakeLeave_AnnualLeaveId",
                table: "TakeLeave",
                column: "AnnualLeaveId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeave_ApprovalPersonId",
                table: "AnnualLeave",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeaveSpecialAdd_ApprovalPersonId",
                table: "AnnualLeaveSpecialAdd",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeaveSpecialAdd_UserInfoId",
                table: "AnnualLeaveSpecialAdd",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnualLeave_UserInfo_ApprovalPersonId",
                table: "AnnualLeave",
                column: "ApprovalPersonId",
                principalTable: "UserInfo",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_AnnualLeave_AnnualLeaveId",
                table: "TakeLeave",
                column: "AnnualLeaveId",
                principalTable: "AnnualLeave",
                principalColumn: "Id");
        }
    }
}
