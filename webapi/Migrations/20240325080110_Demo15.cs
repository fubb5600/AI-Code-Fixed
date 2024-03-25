using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SickLeaveFile");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "TakeLeave",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "TakeLeave",
                type: "varchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadDate",
                table: "TakeLeave",
                type: "datetime",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "Path",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "UploadDate",
                table: "TakeLeave");

            migrationBuilder.CreateTable(
                name: "SickLeaveFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TakeLeaveId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true)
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

            migrationBuilder.CreateIndex(
                name: "IX_SickLeaveFile_TakeLeaveId",
                table: "SickLeaveFile",
                column: "TakeLeaveId",
                unique: true);
        }
    }
}
