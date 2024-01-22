using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo27 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StampType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StampType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StampApply",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IssueNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    StampTypeId = table.Column<int>(type: "int", nullable: false),
                    CooperationUnitId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StampApply", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StampApply_CooperationUnit_CooperationUnitId",
                        column: x => x.CooperationUnitId,
                        principalTable: "CooperationUnit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StampApply_StampType_StampTypeId",
                        column: x => x.StampTypeId,
                        principalTable: "StampType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StampApply_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_CooperationUnitId",
                table: "StampApply",
                column: "CooperationUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_StampTypeId",
                table: "StampApply",
                column: "StampTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_UserInfoId",
                table: "StampApply",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StampApply");

            migrationBuilder.DropTable(
                name: "StampType");
        }
    }
}
