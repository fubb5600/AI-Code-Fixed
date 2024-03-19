using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IDNo",
                table: "UserInfo");

            migrationBuilder.DropColumn(
                name: "Tel",
                table: "UserInfo");

            migrationBuilder.CreateTable(
                name: "PersonalInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Gender = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    BloodType = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Birth = table.Column<DateTime>(type: "datetime", nullable: false),
                    MaritalStatus = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    IDNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MobilePhone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ResidenceAddr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmergencyContact = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    Relationships = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HomePhone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CellPhone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CollegeGraduated = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Department = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Degree = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    GraduationOrNot = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    WithdrawalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonalInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonalInfo_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Certificate",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CertificateName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certificate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Certificate_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FamilyBackground",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RelativeTitle = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Job = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyBackground", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FamilyBackground_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PracticalExperience",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MainService = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Project = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime", nullable: false),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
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
                    Skill = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "WorkExperience",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Company = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LeavingDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    LeavingReason = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PersonalInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkExperience", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkExperience_PersonalInfo_PersonalInfoId",
                        column: x => x.PersonalInfoId,
                        principalTable: "PersonalInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Certificate_PersonalInfoId",
                table: "Certificate",
                column: "PersonalInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_FamilyBackground_PersonalInfoId",
                table: "FamilyBackground",
                column: "PersonalInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonalInfo_UserInfoId",
                table: "PersonalInfo",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticalExperience_PersonalInfoId",
                table: "PracticalExperience",
                column: "PersonalInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_Summary_PersonalInfoId",
                table: "Summary",
                column: "PersonalInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkExperience_PersonalInfoId",
                table: "WorkExperience",
                column: "PersonalInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Certificate");

            migrationBuilder.DropTable(
                name: "FamilyBackground");

            migrationBuilder.DropTable(
                name: "PracticalExperience");

            migrationBuilder.DropTable(
                name: "Summary");

            migrationBuilder.DropTable(
                name: "WorkExperience");

            migrationBuilder.DropTable(
                name: "PersonalInfo");

            migrationBuilder.AddColumn<string>(
                name: "IDNo",
                table: "UserInfo",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tel",
                table: "UserInfo",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);
        }
    }
}
