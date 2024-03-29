using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnnualLeaveId",
                table: "TakeLeave",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_AnnualLeaveId",
                table: "TakeLeave",
                column: "AnnualLeaveId");

            migrationBuilder.AddForeignKey(
                name: "FK_TakeLeave_AnnualLeave_AnnualLeaveId",
                table: "TakeLeave",
                column: "AnnualLeaveId",
                principalTable: "AnnualLeave",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TakeLeave_AnnualLeave_AnnualLeaveId",
                table: "TakeLeave");

            migrationBuilder.DropIndex(
                name: "IX_TakeLeave_AnnualLeaveId",
                table: "TakeLeave");

            migrationBuilder.DropColumn(
                name: "AnnualLeaveId",
                table: "TakeLeave");
        }
    }
}
