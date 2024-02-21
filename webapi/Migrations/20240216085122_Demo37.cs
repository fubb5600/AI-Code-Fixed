using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo37 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentCategory",
                table: "StampApply");

            migrationBuilder.AddColumn<string>(
                name: "DocumentCategoryOther",
                table: "StampApply",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DocumentTypeId",
                table: "StampApply",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DocumentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StampDocumentType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_DocumentTypeId",
                table: "StampApply",
                column: "DocumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_StampApply_DocumentType_DocumentTypeId",
                table: "StampApply",
                column: "DocumentTypeId",
                principalTable: "DocumentType",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StampApply_DocumentType_DocumentTypeId",
                table: "StampApply");

            migrationBuilder.DropTable(
                name: "DocumentType");

            migrationBuilder.DropIndex(
                name: "IX_StampApply_DocumentTypeId",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "DocumentCategoryOther",
                table: "StampApply");

            migrationBuilder.DropColumn(
                name: "DocumentTypeId",
                table: "StampApply");

            migrationBuilder.AddColumn<string>(
                name: "DocumentCategory",
                table: "StampApply",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "");
        }
    }
}
