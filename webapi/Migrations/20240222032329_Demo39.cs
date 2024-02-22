using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo39 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FieldWork_CooperationUnit_CooperationUnitId",
                table: "FieldWork");

            migrationBuilder.DropForeignKey(
                name: "FK_StampApply_CooperationUnit_CooperationUnitId",
                table: "StampApply");

            migrationBuilder.DropTable(
                name: "CooperationUnit");

            migrationBuilder.DropIndex(
                name: "IX_StampApply_CooperationUnitId",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "CooperationUnitId",
                table: "StampApply");

            migrationBuilder.RenameColumn(
                name: "CooperationUnitId",
                table: "FieldWork",
                newName: "FieldLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_FieldWork_CooperationUnitId",
                table: "FieldWork",
                newName: "IX_FieldWork_FieldLocationId");

            migrationBuilder.AddColumn<int>(
                name: "FieldLocationId",
                table: "StampApply",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FieldLocation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldLocation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldLocation_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_FieldLocationId",
                table: "StampApply",
                column: "FieldLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldLocation_UserInfoId",
                table: "FieldLocation",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_FieldWork_FieldLocation_FieldLocationId",
                table: "FieldWork",
                column: "FieldLocationId",
                principalTable: "FieldLocation",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StampApply_FieldLocation_FieldLocationId",
                table: "StampApply",
                column: "FieldLocationId",
                principalTable: "FieldLocation",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FieldWork_FieldLocation_FieldLocationId",
                table: "FieldWork");

            migrationBuilder.DropForeignKey(
                name: "FK_StampApply_FieldLocation_FieldLocationId",
                table: "StampApply");

            migrationBuilder.DropTable(
                name: "FieldLocation");

            migrationBuilder.DropIndex(
                name: "IX_StampApply_FieldLocationId",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "FieldLocationId",
                table: "StampApply");

            migrationBuilder.RenameColumn(
                name: "FieldLocationId",
                table: "FieldWork",
                newName: "CooperationUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_FieldWork_FieldLocationId",
                table: "FieldWork",
                newName: "IX_FieldWork_CooperationUnitId");

            migrationBuilder.AddColumn<int>(
                name: "CooperationUnitId",
                table: "StampApply",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CooperationUnit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    UnitName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CooperationUnit", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_CooperationUnitId",
                table: "StampApply",
                column: "CooperationUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_FieldWork_CooperationUnit_CooperationUnitId",
                table: "FieldWork",
                column: "CooperationUnitId",
                principalTable: "CooperationUnit",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StampApply_CooperationUnit_CooperationUnitId",
                table: "StampApply",
                column: "CooperationUnitId",
                principalTable: "CooperationUnit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
