using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo36 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApprovalContent",
                table: "StampApply",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "StampApply",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalPersonId",
                table: "StampApply",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ApprovalStatus",
                table: "StampApply",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentCategory",
                table: "StampApply",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "StampDate",
                table: "StampApply",
                type: "datetime",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "StampApplyFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    StampApplyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StampApplyFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StampApplyFile_StampApply_StampApplyId",
                        column: x => x.StampApplyId,
                        principalTable: "StampApply",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_ApprovalPersonId",
                table: "StampApply",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApplyFile_StampApplyId",
                table: "StampApplyFile",
                column: "StampApplyId");

            migrationBuilder.AddForeignKey(
                name: "FK_StampApply_UserInfo_ApprovalPersonId",
                table: "StampApply",
                column: "ApprovalPersonId",
                principalTable: "UserInfo",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StampApply_UserInfo_ApprovalPersonId",
                table: "StampApply");

            migrationBuilder.DropTable(
                name: "StampApplyFile");

            migrationBuilder.DropIndex(
                name: "IX_StampApply_ApprovalPersonId",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "ApprovalContent",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "ApprovalPersonId",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "DocumentCategory",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "StampDate",
                table: "StampApply");
        }
    }
}
