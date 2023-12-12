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
                name: "FK_AnnouncePublish_AnnouncePublishFile_AnnouncePublishFileId",
                table: "AnnouncePublish");

            migrationBuilder.DropIndex(
                name: "IX_AnnouncePublish_AnnouncePublishFileId",
                table: "AnnouncePublish");

            migrationBuilder.DropColumn(
                name: "AnnouncePublishFileId",
                table: "AnnouncePublish");

            migrationBuilder.AddColumn<int>(
                name: "AnnouncePublishId",
                table: "AnnouncePublishFile",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncePublishFile_AnnouncePublishId",
                table: "AnnouncePublishFile",
                column: "AnnouncePublishId");

            migrationBuilder.AddForeignKey(
                name: "FK_AnnouncePublishFile_AnnouncePublish_AnnouncePublishId",
                table: "AnnouncePublishFile",
                column: "AnnouncePublishId",
                principalTable: "AnnouncePublish",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AnnouncePublishFile_AnnouncePublish_AnnouncePublishId",
                table: "AnnouncePublishFile");

            migrationBuilder.DropIndex(
                name: "IX_AnnouncePublishFile_AnnouncePublishId",
                table: "AnnouncePublishFile");

            migrationBuilder.DropColumn(
                name: "AnnouncePublishId",
                table: "AnnouncePublishFile");

            migrationBuilder.AddColumn<int>(
                name: "AnnouncePublishFileId",
                table: "AnnouncePublish",
                type: "int",
                nullable: true);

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
    }
}
