using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PracticalExperience");

            migrationBuilder.DropTable(
                name: "Summary");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "WorkExperience",
                newName: "Position");

            migrationBuilder.RenameColumn(
                name: "LeavingReason",
                table: "WorkExperience",
                newName: "ReasonForLeaving");

            migrationBuilder.RenameColumn(
                name: "LeavingDate",
                table: "WorkExperience",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "Company",
                table: "WorkExperience",
                newName: "ServiceUnit");

            migrationBuilder.RenameColumn(
                name: "AppointmentDate",
                table: "WorkExperience",
                newName: "EndDate");

            migrationBuilder.CreateTable(
                name: "AchievementExperience",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceObject = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProjectName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ProjectDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AchievementExperience", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AchievementExperience_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SkillRecord",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TechnicalSkill = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillRecord", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SkillRecord_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AchievementExperience_PersonalInfoId",
                table: "AchievementExperience",
                column: "PersonalInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_SkillRecord_PersonalInfoId",
                table: "SkillRecord",
                column: "PersonalInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AchievementExperience");

            migrationBuilder.DropTable(
                name: "SkillRecord");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "WorkExperience",
                newName: "LeavingDate");

            migrationBuilder.RenameColumn(
                name: "ServiceUnit",
                table: "WorkExperience",
                newName: "Company");

            migrationBuilder.RenameColumn(
                name: "ReasonForLeaving",
                table: "WorkExperience",
                newName: "LeavingReason");

            migrationBuilder.RenameColumn(
                name: "Position",
                table: "WorkExperience",
                newName: "Title");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "WorkExperience",
                newName: "AppointmentDate");

            migrationBuilder.CreateTable(
                name: "PracticalExperience",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    MainService = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Project = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticalExperience", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PracticalExperience_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Summary",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false),
                    Skill = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Summary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Summary_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PracticalExperience_PersonalInfoId",
                table: "PracticalExperience",
                column: "PersonalInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Summary_PersonalInfoId",
                table: "Summary",
                column: "PersonalInfoId");
        }
    }
}
