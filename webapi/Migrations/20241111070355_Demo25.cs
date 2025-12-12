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
            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "UserInfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Company",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    StartLunchBreak = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndLunchBreak = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserInfo_CompanyId",
                table: "UserInfo",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserInfo_Company_CompanyId",
                table: "UserInfo",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserInfo_Company_CompanyId",
                table: "UserInfo");

            migrationBuilder.DropTable(
                name: "Company");

            migrationBuilder.DropIndex(
                name: "IX_UserInfo_CompanyId",
                table: "UserInfo");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "UserInfo");
        }
    }
}
