using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SignInStatusID",
                table: "SignIn",
                newName: "SignInStatusTypeId");

            migrationBuilder.CreateTable(
                name: "SignInStatusType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignInStatusType", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SignInStatusType",
                columns: new[] { "Id", "TypeName" },
                values: new object[,]
                {
                    { 1, "已登錄" },
                    { 2, "未登錄" },
                    { 3, "休假中" },
                    { 4, "外勤" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SignIn_SignInStatusTypeId",
                table: "SignIn",
                column: "SignInStatusTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_SignIn_SignInStatusType_SignInStatusTypeId",
                table: "SignIn",
                column: "SignInStatusTypeId",
                principalTable: "SignInStatusType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SignIn_SignInStatusType_SignInStatusTypeId",
                table: "SignIn");

            migrationBuilder.DropTable(
                name: "SignInStatusType");

            migrationBuilder.DropIndex(
                name: "IX_SignIn_SignInStatusTypeId",
                table: "SignIn");

            migrationBuilder.RenameColumn(
                name: "SignInStatusTypeId",
                table: "SignIn",
                newName: "SignInStatusID");
        }
    }
}
