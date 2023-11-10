using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnnualLeaveRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AnnualLeaveDays = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveHours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualLeaveRule", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnnualLeave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    AnnualLeaveDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false),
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
                        name: "FK_AnnualLeave_TakeLeaveType_TakeLeaveTypeId",
                        column: x => x.TakeLeaveTypeId,
                        principalTable: "TakeLeaveType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AnnualLeave_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AnnualLeaveRule",
                columns: new[] { "Id", "AnnualLeaveDays", "AnnualLeaveHours", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 0, 0, "未滿6個月", "LessSixMonths" },
                    { 2, 3, 0, "6個月至未滿1年", "LessOneYear" },
                    { 3, 7, 0, "滿第1年", "OneYear" },
                    { 4, 10, 0, "滿第2年", "TwoYear" },
                    { 5, 14, 0, "滿第3年", "ThreeYear" },
                    { 6, 14, 0, "滿第4年", "FourYear" },
                    { 7, 15, 0, "滿第5年", "FiveYear" },
                    { 8, 15, 0, "滿第6年", "SixYear" },
                    { 9, 15, 0, "滿第7年", "SevenYear" },
                    { 10, 15, 0, "滿第8年", "EightYear" },
                    { 11, 15, 0, "滿第9年", "NineYear" },
                    { 12, 16, 0, "滿第10年", "TenYear" },
                    { 13, 17, 0, "滿第11年", "ElevenYear" },
                    { 14, 18, 0, "滿第12年", "TwelveYear" },
                    { 15, 19, 0, "滿第13年", "ThirteenYear" },
                    { 16, 20, 0, "滿第14年", "FourteenYear" },
                    { 17, 21, 0, "滿第15年", "FifteenYear" },
                    { 18, 22, 0, "滿第16年", "SixteenYear" },
                    { 19, 23, 0, "滿第17年", "SeventeenYear" },
                    { 20, 24, 0, "滿第18年", "EighteenYear" },
                    { 21, 25, 0, "滿第19年", "NineteenYear" },
                    { 22, 26, 0, "滿第20年", "TwentyYear" },
                    { 23, 27, 0, "滿第21年", "TwentyOneYear" },
                    { 24, 28, 0, "滿第22年", "TwentyTwoYear" },
                    { 25, 29, 0, "滿第23年", "TwentyThreeYear" },
                    { 26, 30, 0, "滿第24年", "TwentyFourYear" },
                    { 27, 30, 0, "滿第25年", "TwentyFiveYear" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeave_AnnualLeaveRuleId",
                table: "AnnualLeave",
                column: "AnnualLeaveRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_AnnualLeave_TakeLeaveTypeId",
                table: "AnnualLeave",
                column: "TakeLeaveTypeId");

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

            migrationBuilder.DropTable(
                name: "AnnualLeaveRule");
        }
    }
}
