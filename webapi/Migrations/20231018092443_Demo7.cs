using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CooperationUnit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UnitName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CooperationUnit", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FieldWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldWorkDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    CooperationUnitId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldWork", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldWork_CooperationUnit_CooperationUnitId",
                        column: x => x.CooperationUnitId,
                        principalTable: "CooperationUnit",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FieldWork_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FieldWork_CooperationUnitId",
                table: "FieldWork",
                column: "CooperationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldWork_UserInfoId",
                table: "FieldWork",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FieldWork");

            migrationBuilder.DropTable(
                name: "CooperationUnit");
        }
    }
}
