using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo26 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserInfoId",
                table: "EventCalendarWithPeople",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_EventCalendarWithPeople_UserInfoId",
                table: "EventCalendarWithPeople",
                column: "UserInfoId");

            migrationBuilder.AddForeignKey(
                name: "FK_EventCalendarWithPeople_UserInfo_UserInfoId",
                table: "EventCalendarWithPeople",
                column: "UserInfoId",
                principalTable: "UserInfo",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EventCalendarWithPeople_UserInfo_UserInfoId",
                table: "EventCalendarWithPeople");

            migrationBuilder.DropIndex(
                name: "IX_EventCalendarWithPeople_UserInfoId",
                table: "EventCalendarWithPeople");

            migrationBuilder.DropColumn(
                name: "UserInfoId",
                table: "EventCalendarWithPeople");
        }
    }
}
