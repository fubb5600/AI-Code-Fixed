using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo24 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EventCalendarId",
                table: "AnnouncePublishFile",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PublishContent",
                table: "AnnouncePublish",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "EventCalendar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    AllDay = table.Column<bool>(type: "bit", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventCalendar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventCalendarWithPeople",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventCalendarId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventCalendarWithPeople", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventCalendarWithPeople_EventCalendar_EventCalendarId",
                        column: x => x.EventCalendarId,
                        principalTable: "EventCalendar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncePublishFile_EventCalendarId",
                table: "AnnouncePublishFile",
                column: "EventCalendarId");

            migrationBuilder.CreateIndex(
                name: "IX_EventCalendarWithPeople_EventCalendarId",
                table: "EventCalendarWithPeople",
                column: "EventCalendarId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnouncePublishFile_EventCalendar_EventCalendarId",
                table: "AnnouncePublishFile",
                column: "EventCalendarId",
                principalTable: "EventCalendar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnouncePublishFile_EventCalendar_EventCalendarId",
                table: "AnnouncePublishFile");

            migrationBuilder.DropTable(
                name: "EventCalendarWithPeople");

            migrationBuilder.DropTable(
                name: "EventCalendar");

            migrationBuilder.DropIndex(
                name: "IX_AnnouncePublishFile_EventCalendarId",
                table: "AnnouncePublishFile");

            migrationBuilder.DropColumn(
                name: "EventCalendarId",
                table: "AnnouncePublishFile");

            migrationBuilder.AlterColumn<string>(
                name: "PublishContent",
                table: "AnnouncePublish",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);
        }
    }
}
