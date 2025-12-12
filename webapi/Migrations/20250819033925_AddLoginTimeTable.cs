using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class AddLoginTimeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 修复重复定义问题，确保唯一性
            migrationBuilder.CreateTable(
                name: "LoginTime",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnglishName = table.Column<string>(nullable: true),
                    OnBoardDate = table.Column<DateTime>(nullable: true),
                    SignInDate = table.Column<DateTime>(nullable: true),
                    SignInStatusTypeId = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginTime", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 修复重复定义问题，确保唯一性
            migrationBuilder.DropTable(
                name: "LoginTime");
        }
    }
}
