using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authority_Group_GroupID",
                table: "Authority");

            migrationBuilder.DropColumn(
                name: "Permissions",
                table: "UserInfo");

            migrationBuilder.RenameColumn(
                name: "GroupID",
                table: "Authority",
                newName: "GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Authority_GroupID",
                table: "Authority",
                newName: "IX_Authority_GroupId");

            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "UserInfo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserInfo_GroupId",
                table: "UserInfo",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Authority_Group_GroupId",
                table: "Authority",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInfo_Group_GroupId",
                table: "UserInfo",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authority_Group_GroupId",
                table: "Authority");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInfo_Group_GroupId",
                table: "UserInfo");

            migrationBuilder.DropIndex(
                name: "IX_UserInfo_GroupId",
                table: "UserInfo");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "UserInfo");

            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "Authority",
                newName: "GroupID");

            migrationBuilder.RenameIndex(
                name: "IX_Authority_GroupId",
                table: "Authority",
                newName: "IX_Authority_GroupID");

            migrationBuilder.AddColumn<string>(
                name: "Permissions",
                table: "UserInfo",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Authority_Group_GroupID",
                table: "Authority",
                column: "GroupID",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
