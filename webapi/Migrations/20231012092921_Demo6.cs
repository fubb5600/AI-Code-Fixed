using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TakeLeaveType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TakeLeave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TakeLeaveDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    TakeLeaveDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    TotalHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SignStatus = table.Column<bool>(type: "bit", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    SignOfUserInfoId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeave", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeave_TakeLeaveType_TakeLeaveTypeId",
                        column: x => x.TakeLeaveTypeId,
                        principalTable: "TakeLeaveType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TakeLeave_UserInfo_SignOfUserInfoId",
                        column: x => x.SignOfUserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeave_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SickLeaveFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    TakeLeaveId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SickLeaveFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SickLeaveFile_TakeLeave_TakeLeaveId",
                        column: x => x.TakeLeaveId,
                        principalTable: "TakeLeave",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "TakeLeaveType",
                columns: new[] { "Id", "TypeName" },
                values: new object[,]
                {
                    { 1, "特休" },
                    { 2, "婚假" },
                    { 3, "喪假" },
                    { 4, "病假" },
                    { 5, "事假" },
                    { 6, "公假" },
                    { 7, "生理假" },
                    { 8, "產假" },
                    { 9, "產檢假" },
                    { 10, "陪產檢及陪產假" },
                    { 11, "安胎假" },
                    { 12, "育嬰留職停薪" },
                    { 13, "家庭照顧假" },
                    { 14, "公傷病假" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SickLeaveFile_TakeLeaveId",
                table: "SickLeaveFile",
                column: "TakeLeaveId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_SignOfUserInfoId",
                table: "TakeLeave",
                column: "SignOfUserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_TakeLeaveTypeId",
                table: "TakeLeave",
                column: "TakeLeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_UserInfoId",
                table: "TakeLeave",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SickLeaveFile");

            migrationBuilder.DropTable(
                name: "TakeLeave");

            migrationBuilder.DropTable(
                name: "TakeLeaveType");
        }
    }
}
