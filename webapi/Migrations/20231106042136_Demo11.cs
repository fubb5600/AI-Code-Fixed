using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnnualLeave");

            migrationBuilder.AddColumn<int>(
                name: "AnnualLeaveYears",
                table: "AnnualLeaveRule",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TakeLeaveSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LeaveMode = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    AddMethod = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false),
                    RestDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    RestDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveRuleId = table.Column<int>(type: "int", nullable: false),
                    LeaveSetterId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                        column: x => x.AnnualLeaveRuleId,
                        principalTable: "AnnualLeaveRule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_TakeLeaveType_TakeLeaveTypeId",
                        column: x => x.TakeLeaveTypeId,
                        principalTable: "TakeLeaveType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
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

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 1,
                column: "AnnualLeaveYears",
                value: -1);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 2,
                column: "AnnualLeaveYears",
                value: 0);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 3,
                column: "AnnualLeaveYears",
                value: 1);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 4,
                column: "AnnualLeaveYears",
                value: 2);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 5,
                column: "AnnualLeaveYears",
                value: 3);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 6,
                column: "AnnualLeaveYears",
                value: 4);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 7,
                column: "AnnualLeaveYears",
                value: 5);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 8,
                column: "AnnualLeaveYears",
                value: 6);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 9,
                column: "AnnualLeaveYears",
                value: 7);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 10,
                column: "AnnualLeaveYears",
                value: 8);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 11,
                column: "AnnualLeaveYears",
                value: 9);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 12,
                column: "AnnualLeaveYears",
                value: 10);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 13,
                column: "AnnualLeaveYears",
                value: 11);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 14,
                column: "AnnualLeaveYears",
                value: 12);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 15,
                column: "AnnualLeaveYears",
                value: 13);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 16,
                column: "AnnualLeaveYears",
                value: 14);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 17,
                column: "AnnualLeaveYears",
                value: 15);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 18,
                column: "AnnualLeaveYears",
                value: 16);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 19,
                column: "AnnualLeaveYears",
                value: 17);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 20,
                column: "AnnualLeaveYears",
                value: 18);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 21,
                column: "AnnualLeaveYears",
                value: 19);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 22,
                column: "AnnualLeaveYears",
                value: 20);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 23,
                column: "AnnualLeaveYears",
                value: 21);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 24,
                column: "AnnualLeaveYears",
                value: 22);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 25,
                column: "AnnualLeaveYears",
                value: 23);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 26,
                column: "AnnualLeaveYears",
                value: 24);

            migrationBuilder.UpdateData(
                table: "AnnualLeaveRule",
                keyColumn: "Id",
                keyValue: 27,
                column: "AnnualLeaveYears",
                value: 25);

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                column: "AnnualLeaveRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_LeaveSetterId",
                table: "TakeLeaveSetting",
                column: "LeaveSetterId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveTypeId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_UserInfoId",
                table: "TakeLeaveSetting",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TakeLeaveSetting");

            migrationBuilder.DropColumn(
                name: "AnnualLeaveYears",
                table: "AnnualLeaveRule");

            migrationBuilder.CreateTable(
                name: "AnnualLeave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnualLeaveRuleId = table.Column<int>(type: "int", nullable: false),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    AnnualLeaveDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false)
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
    }
}
