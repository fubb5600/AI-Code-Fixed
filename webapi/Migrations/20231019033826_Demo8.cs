using System;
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
            migrationBuilder.RenameColumn(
                name: "FieldWorkDate",
                table: "FieldWork",
                newName: "FieldWorkDateS");

            migrationBuilder.AddColumn<DateTime>(
                name: "FieldWorkDateE",
                table: "FieldWork",
                type: "datetime",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FieldWorkDateE",
                table: "FieldWork");

            migrationBuilder.RenameColumn(
                name: "FieldWorkDateS",
                table: "FieldWork",
                newName: "FieldWorkDate");
        }
    }
}
