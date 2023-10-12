using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SignIn_UserInfo_UserInfoId",
                table: "SignIn");

            migrationBuilder.AlterColumn<int>(
                name: "UserInfoId",
                table: "SignIn",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SignInStatusID",
                table: "SignIn",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_SignIn_UserInfo_UserInfoId",
                table: "SignIn",
                column: "UserInfoId",
                principalTable: "UserInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SignIn_UserInfo_UserInfoId",
                table: "SignIn");

            migrationBuilder.DropColumn(
                name: "SignInStatusID",
                table: "SignIn");

            migrationBuilder.AlterColumn<int>(
                name: "UserInfoId",
                table: "SignIn",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_SignIn_UserInfo_UserInfoId",
                table: "SignIn",
                column: "UserInfoId",
                principalTable: "UserInfo",
                principalColumn: "Id");
        }
    }
}
