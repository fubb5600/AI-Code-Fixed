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
            migrationBuilder.DropColumn(
                name: "FileName",
                table: "AnnouncePublish");

            migrationBuilder.DropColumn(
                name: "Path",
                table: "AnnouncePublish");

            migrationBuilder.DropColumn(
                name: "UploadDate",
                table: "AnnouncePublish");

            migrationBuilder.AddColumn<int>(
                name: "AnnouncePublishFileId",
                table: "AnnouncePublish",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AnnouncePublishFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnouncePublishFile", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncePublish_AnnouncePublishFileId",
                table: "AnnouncePublish",
                column: "AnnouncePublishFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnouncePublish_AnnouncePublishFile_AnnouncePublishFileId",
                table: "AnnouncePublish",
                column: "AnnouncePublishFileId",
                principalTable: "AnnouncePublishFile",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnouncePublish_AnnouncePublishFile_AnnouncePublishFileId",
                table: "AnnouncePublish");

            migrationBuilder.DropTable(
                name: "AnnouncePublishFile");

            migrationBuilder.DropIndex(
                name: "IX_AnnouncePublish_AnnouncePublishFileId",
                table: "AnnouncePublish");

            migrationBuilder.DropColumn(
                name: "AnnouncePublishFileId",
                table: "AnnouncePublish");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "AnnouncePublish",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "AnnouncePublish",
                type: "varchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UploadDate",
                table: "AnnouncePublish",
                type: "datetime",
                nullable: true);
        }
    }
}
