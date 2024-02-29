using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class Demo1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnnouncePublish",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnounceDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ExpirDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PublishContent = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnouncePublish", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnnualLeaveRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AnnualLeaveDays = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveHours = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveYears = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnualLeaveRule", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventCalendar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    AllDay = table.Column<bool>(type: "bit", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventCalendar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "TakeLeaveType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    EnglishName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IDNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Tel = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Account = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OnBoardDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: true),
                    Permissions = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AnnouncePublishFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    AnnouncePublishId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnnouncePublishFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AnnouncePublishFile_AnnouncePublish_AnnouncePublishId",
                        column: x => x.AnnouncePublishId,
                        principalTable: "AnnouncePublish",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TakeLeaveDaysRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Days = table.Column<int>(type: "int", nullable: true),
                    Hours = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    SalaryStandard = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    AdvanceLeave = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TakeLeaveTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveDaysRule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeaveDaysRule_TakeLeaveType_TakeLeaveTypeId",
                        column: x => x.TakeLeaveTypeId,
                        principalTable: "TakeLeaveType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentType_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventCalendarWithPeople",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    EventCalendarId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventCalendarWithPeople", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventCalendarWithPeople_EventCalendar_EventCalendarId",
                        column: x => x.EventCalendarId,
                        principalTable: "EventCalendar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventCalendarWithPeople_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "ProjectManagement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectManagement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectManagement_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SignIn",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SignInDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    SignInStatusTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignIn", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SignIn_SignInStatusType_SignInStatusTypeId",
                        column: x => x.SignInStatusTypeId,
                        principalTable: "SignInStatusType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SignIn_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StampType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    UserInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StampType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StampType_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TakeLeave",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TakeLeaveDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    TakeLeaveDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    TotalHours = table.Column<float>(type: "real", nullable: false),
                    SignStatus = table.Column<bool>(type: "bit", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    TakeLeaveDaysRuleId = table.Column<int>(type: "int", nullable: true),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeave", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeave_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                        column: x => x.TakeLeaveDaysRuleId,
                        principalTable: "TakeLeaveDaysRule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeave_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeave_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TakeLeaveSetting",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    CalculateSign = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    TakeLeaveHourSet = table.Column<float>(type: "real", nullable: true),
                    RestDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    RestDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    AnnualLeaveRuleId = table.Column<int>(type: "int", nullable: true),
                    LeaveSetterId = table.Column<int>(type: "int", nullable: true),
                    TakeLeaveDaysRuleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TakeLeaveSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_AnnualLeaveRule_AnnualLeaveRuleId",
                        column: x => x.AnnualLeaveRuleId,
                        principalTable: "AnnualLeaveRule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_TakeLeaveDaysRule_TakeLeaveDaysRuleId",
                        column: x => x.TakeLeaveDaysRuleId,
                        principalTable: "TakeLeaveDaysRule",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_UserInfo_LeaveSetterId",
                        column: x => x.LeaveSetterId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TakeLeaveSetting_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FieldWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldWorkDateS = table.Column<DateTime>(type: "datetime", nullable: false),
                    FieldWorkDateE = table.Column<DateTime>(type: "datetime", nullable: false),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EditDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    FieldLocationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldWork", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldWork_FieldLocation_FieldLocationId",
                        column: x => x.FieldLocationId,
                        principalTable: "FieldLocation",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FieldWork_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeApplyApproval",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeApplyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Total = table.Column<int>(type: "int", nullable: false),
                    ApprovalStatus = table.Column<bool>(type: "bit", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    ApprovalContent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentStatus = table.Column<bool>(type: "bit", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true),
                    ProjectManagementId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeApplyApproval", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeApplyApproval_ProjectManagement_ProjectManagementId",
                        column: x => x.ProjectManagementId,
                        principalTable: "ProjectManagement",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeApplyApproval_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StampApply",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StampDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IssueNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    ApprovalStatus = table.Column<bool>(type: "bit", nullable: true),
                    ApprovalContent = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DocumentCategoryOther = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: true),
                    StampTypeId = table.Column<int>(type: "int", nullable: true),
                    DocumentTypeId = table.Column<int>(type: "int", nullable: true),
                    FieldLocationId = table.Column<int>(type: "int", nullable: false),
                    ApprovalPersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StampApply", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StampApply_DocumentType_DocumentTypeId",
                        column: x => x.DocumentTypeId,
                        principalTable: "DocumentType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StampApply_FieldLocation_FieldLocationId",
                        column: x => x.FieldLocationId,
                        principalTable: "FieldLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StampApply_StampType_StampTypeId",
                        column: x => x.StampTypeId,
                        principalTable: "StampType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StampApply_UserInfo_ApprovalPersonId",
                        column: x => x.ApprovalPersonId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StampApply_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SickLeaveFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    TakeLeaveId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SickLeaveFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SickLeaveFile_TakeLeave_TakeLeaveId",
                        column: x => x.TakeLeaveId,
                        principalTable: "TakeLeave",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeApply",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    Count = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<int>(type: "int", nullable: false),
                    ReceiptNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Memo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    UserInfoId = table.Column<int>(type: "int", nullable: false),
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false),
                    FeeApplyApprovalId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeApply", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeApply_FeeApplyApproval_FeeApplyApprovalId",
                        column: x => x.FeeApplyApprovalId,
                        principalTable: "FeeApplyApproval",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FeeApply_PaymentType_PaymentTypeId",
                        column: x => x.PaymentTypeId,
                        principalTable: "PaymentType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeApply_UserInfo_UserInfoId",
                        column: x => x.UserInfoId,
                        principalTable: "UserInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StampApplyFile",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UploadDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    Path = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: true),
                    StampApplyId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StampApplyFile", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StampApplyFile_StampApply_StampApplyId",
                        column: x => x.StampApplyId,
                        principalTable: "StampApply",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AnnualLeaveRule",
                columns: new[] { "Id", "AnnualLeaveDays", "AnnualLeaveHours", "AnnualLeaveYears", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 0, 0, -1, "未滿6個月", "LessSixMonths" },
                    { 2, 3, 24, 0, "6個月至未滿1年", "LessOneYear" },
                    { 3, 7, 56, 1, "滿第1年", "OneYear" },
                    { 4, 10, 80, 2, "滿第2年", "TwoYear" },
                    { 5, 14, 112, 3, "滿第3年", "ThreeYear" },
                    { 6, 14, 112, 4, "滿第4年", "FourYear" },
                    { 7, 15, 120, 5, "滿第5年", "FiveYear" },
                    { 8, 15, 120, 6, "滿第6年", "SixYear" },
                    { 9, 15, 120, 7, "滿第7年", "SevenYear" },
                    { 10, 15, 120, 8, "滿第8年", "EightYear" },
                    { 11, 15, 120, 9, "滿第9年", "NineYear" },
                    { 12, 16, 128, 10, "滿第10年", "TenYear" },
                    { 13, 17, 136, 11, "滿第11年", "ElevenYear" },
                    { 14, 18, 144, 12, "滿第12年", "TwelveYear" },
                    { 15, 19, 152, 13, "滿第13年", "ThirteenYear" },
                    { 16, 20, 160, 14, "滿第14年", "FourteenYear" },
                    { 17, 21, 168, 15, "滿第15年", "FifteenYear" },
                    { 18, 22, 176, 16, "滿第16年", "SixteenYear" },
                    { 19, 23, 184, 17, "滿第17年", "SeventeenYear" },
                    { 20, 24, 192, 18, "滿第18年", "EighteenYear" },
                    { 21, 25, 200, 19, "滿第19年", "NineteenYear" },
                    { 22, 26, 208, 20, "滿第20年", "TwentyYear" },
                    { 23, 27, 216, 21, "滿第21年", "TwentyOneYear" },
                    { 24, 28, 224, 22, "滿第22年", "TwentyTwoYear" },
                    { 25, 29, 232, 23, "滿第23年", "TwentyThreeYear" },
                    { 26, 30, 240, 24, "滿第24年", "TwentyFourYear" },
                    { 27, 30, 240, 25, "滿第25年", "TwentyFiveYear" }
                });

            migrationBuilder.InsertData(
                table: "PaymentType",
                columns: new[] { "Id", "TypeName" },
                values: new object[,]
                {
                    { 1, "管銷成本" },
                    { 2, "專案成本" }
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

            migrationBuilder.InsertData(
                table: "TakeLeaveType",
                columns: new[] { "Id", "TypeName" },
                values: new object[,]
                {
                    { 1, "特休" },
                    { 2, "婚假" },
                    { 3, "喪假" },
                    { 4, "病假" },
                    { 5, "事假" },
                    { 6, "公假" },
                    { 7, "生理假" },
                    { 8, "產假" },
                    { 9, "產檢假" },
                    { 10, "陪產檢及陪產假" },
                    { 11, "安胎假" },
                    { 12, "育嬰留職停薪" },
                    { 13, "家庭照顧假" },
                    { 14, "公傷病假" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AnnouncePublishFile_AnnouncePublishId",
                table: "AnnouncePublishFile",
                column: "AnnouncePublishId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentType_UserInfoId",
                table: "DocumentType",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_EventCalendarWithPeople_EventCalendarId",
                table: "EventCalendarWithPeople",
                column: "EventCalendarId");

            migrationBuilder.CreateIndex(
                name: "IX_EventCalendarWithPeople_UserInfoId",
                table: "EventCalendarWithPeople",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApply_FeeApplyApprovalId",
                table: "FeeApply",
                column: "FeeApplyApprovalId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApply_PaymentTypeId",
                table: "FeeApply",
                column: "PaymentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApply_UserInfoId",
                table: "FeeApply",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApplyApproval_ApprovalPersonId",
                table: "FeeApplyApproval",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeApplyApproval_ProjectManagementId",
                table: "FeeApplyApproval",
                column: "ProjectManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldLocation_UserInfoId",
                table: "FieldLocation",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldWork_FieldLocationId",
                table: "FieldWork",
                column: "FieldLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FieldWork_UserInfoId",
                table: "FieldWork",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectManagement_UserInfoId",
                table: "ProjectManagement",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_SickLeaveFile_TakeLeaveId",
                table: "SickLeaveFile",
                column: "TakeLeaveId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SignIn_SignInStatusTypeId",
                table: "SignIn",
                column: "SignInStatusTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_SignIn_UserInfoId",
                table: "SignIn",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_ApprovalPersonId",
                table: "StampApply",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_DocumentTypeId",
                table: "StampApply",
                column: "DocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_FieldLocationId",
                table: "StampApply",
                column: "FieldLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_StampTypeId",
                table: "StampApply",
                column: "StampTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApply_UserInfoId",
                table: "StampApply",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_StampApplyFile_StampApplyId",
                table: "StampApplyFile",
                column: "StampApplyId");

            migrationBuilder.CreateIndex(
                name: "IX_StampType_UserInfoId",
                table: "StampType",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_ApprovalPersonId",
                table: "TakeLeave",
                column: "ApprovalPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_TakeLeaveDaysRuleId",
                table: "TakeLeave",
                column: "TakeLeaveDaysRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeave_UserInfoId",
                table: "TakeLeave",
                column: "UserInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveDaysRule_TakeLeaveTypeId",
                table: "TakeLeaveDaysRule",
                column: "TakeLeaveTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_AnnualLeaveRuleId",
                table: "TakeLeaveSetting",
                column: "AnnualLeaveRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_LeaveSetterId",
                table: "TakeLeaveSetting",
                column: "LeaveSetterId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_TakeLeaveDaysRuleId",
                table: "TakeLeaveSetting",
                column: "TakeLeaveDaysRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_TakeLeaveSetting_UserInfoId",
                table: "TakeLeaveSetting",
                column: "UserInfoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AnnouncePublishFile");

            migrationBuilder.DropTable(
                name: "EventCalendarWithPeople");

            migrationBuilder.DropTable(
                name: "FeeApply");

            migrationBuilder.DropTable(
                name: "FieldWork");

            migrationBuilder.DropTable(
                name: "SickLeaveFile");

            migrationBuilder.DropTable(
                name: "SignIn");

            migrationBuilder.DropTable(
                name: "StampApplyFile");

            migrationBuilder.DropTable(
                name: "TakeLeaveSetting");

            migrationBuilder.DropTable(
                name: "AnnouncePublish");

            migrationBuilder.DropTable(
                name: "EventCalendar");

            migrationBuilder.DropTable(
                name: "FeeApplyApproval");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.DropTable(
                name: "TakeLeave");

            migrationBuilder.DropTable(
                name: "SignInStatusType");

            migrationBuilder.DropTable(
                name: "StampApply");

            migrationBuilder.DropTable(
                name: "AnnualLeaveRule");

            migrationBuilder.DropTable(
                name: "ProjectManagement");

            migrationBuilder.DropTable(
                name: "TakeLeaveDaysRule");

            migrationBuilder.DropTable(
                name: "DocumentType");

            migrationBuilder.DropTable(
                name: "FieldLocation");

            migrationBuilder.DropTable(
                name: "StampType");

            migrationBuilder.DropTable(
                name: "TakeLeaveType");

            migrationBuilder.DropTable(
                name: "UserInfo");
        }
    }
}
