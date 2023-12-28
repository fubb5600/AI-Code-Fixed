using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnouncePublishFile_EventCalendar_EventCalendarId",
                table: "AnnouncePublishFile");

            migrationBuilder.DropIndex(
                name: "IX_AnnouncePublishFile_EventCalendarId",
                table: "AnnouncePublishFile");

            migrationBuilder.DropColumn(
                name: "EventCalendarId",
                table: "AnnouncePublishFile");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "EventCalendar",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "EventCalendar",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "EventCalendar");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "EventCalendar",
                type: "datetime",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime");

            migrationBuilder.AddColumn<int>(
                name: "EventCalendarId",
                table: "AnnouncePublishFile",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncePublishFile_EventCalendarId",
                table: "AnnouncePublishFile",
                column: "EventCalendarId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnouncePublishFile_EventCalendar_EventCalendarId",
                table: "AnnouncePublishFile",
                column: "EventCalendarId",
                principalTable: "EventCalendar",
                principalColumn: "Id");
        }
    }
}
