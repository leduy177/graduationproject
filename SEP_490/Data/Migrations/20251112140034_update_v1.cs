using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class update_v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Investors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SponsorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Investor__3214EC073BA7A889", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KnowledgeItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnowledgeItem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "persons",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    full_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    dob = table.Column<DateOnly>(type: "date", nullable: false),
                    CitizenId = table.Column<string>(name: "CitizenId ", type: "nvarchar(15)", maxLength: 15, nullable: false),
                    gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    status = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__persons__3213E83FA7581DF9", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PostInClub",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PostInCl__3214EC07CD759DE0", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RegistrationType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Registra__3214EC076A60B676", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StyleClub",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__StyleClu__3214EC070380459A", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StyleEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__StyleEve__3214EC07404847B3", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeActivity",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: true, defaultValue: 1),
                    Level = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TypeActi__3214EC0749F4D82D", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeOfNews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TypeOfNe__3214EC07C0F50457", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Staff",
                columns: table => new
                {
                    staff_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    staff_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    hire_date = table.Column<DateOnly>(type: "date", nullable: true),
                    contract_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    person_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Staff__1963DD9CE02667C3", x => x.staff_id);
                    table.ForeignKey(
                        name: "FK_Staff_Person",
                        column: x => x.person_id,
                        principalTable: "persons",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Intake_year = table.Column<int>(type: "int", nullable: true),
                    Level = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    GPa = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Major_Id = table.Column<int>(type: "int", nullable: true),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Students__3214EC074A323651", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Student_Person",
                        column: x => x.PersonId,
                        principalTable: "persons",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Club",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<int>(type: "int", nullable: false),
                    StyleId = table.Column<int>(type: "int", nullable: false),
                    FileImage = table.Column<string>(type: "varchar(max)", unicode: false, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Club__3214EC076A71CD16", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Club_Style",
                        column: x => x.StyleId,
                        principalTable: "StyleClub",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Event",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StyleEventID = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Event__3214EC07C47E2D2E", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Event_Style",
                        column: x => x.StyleEventID,
                        principalTable: "StyleEvent",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserAccount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: true),
                    StudentCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAccount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAccount_Staff_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staff",
                        principalColumn: "staff_id");
                    table.ForeignKey(
                        name: "FK_UserAccount_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClubInfomation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Facebook = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Instagram = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClubInfomation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClubInfomation_Club_ClubId",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<int>(type: "int", nullable: false),
                    LeaderId = table.Column<int>(type: "int", nullable: true),
                    ClubId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Groups__3214EC079CF44433", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Groups_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InvestorClubs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvestedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Investor__3214EC070AD2B2EA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestorClub_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InvestorClub_Investor",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ActionInEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsAction = table.Column<int>(type: "int", nullable: false),
                    Deadline = table.Column<DateOnly>(type: "date", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ActionIn__3214EC07248FD41C", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActionInEvent_Event",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClubEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ClubEven__3214EC07746D1FEF", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClubEvent_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClubEvent_Event",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InvestorEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvestorId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvestedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Investor__3214EC07F6A59B9C", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestorEvent_Event",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_InvestorEvent_Investor",
                        column: x => x.InvestorId,
                        principalTable: "Investors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_UserAccount_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_UserAccount_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_UserAccount_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_UserAccount_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessage_UserAccount_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "ClubAccount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserAccountId = table.Column<int>(type: "int", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    AccountName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<int>(type: "int", nullable: false),
                    ClubPostId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ClubAcco__3214EC07BA9DA249", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClubAccount_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClubAccount_PostInClub",
                        column: x => x.ClubPostId,
                        principalTable: "PostInClub",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClubAccount_UserAccount",
                        column: x => x.UserAccountId,
                        principalTable: "UserAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserAccountId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Log__3214EC077CC1CE8C", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Log_UserAccount",
                        column: x => x.UserAccountId,
                        principalTable: "UserAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClubActionEvent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubEventId = table.Column<int>(type: "int", nullable: false),
                    ActionEventId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Deadline = table.Column<DateOnly>(type: "date", nullable: true),
                    IsAction = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ClubActi__3214EC076F738436", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClubActionEvent_ActionInEvent",
                        column: x => x.ActionEventId,
                        principalTable: "ActionInEvent",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClubActionEvent_ClubEvent",
                        column: x => x.ClubEventId,
                        principalTable: "ClubEvent",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Activity",
                columns: table => new
                {
                    ActivityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ActivityDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MainImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BackGround = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Activity__45F4A7910178E5A2", x => x.ActivityId);
                    table.ForeignKey(
                        name: "FK_Activity_TypeActivity",
                        column: x => x.TypeId,
                        principalTable: "TypeActivity",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK__Activity__ClubId__0C85DE4D",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK__Activity__Create__0D7A0286",
                        column: x => x.CreatedBy,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK__Activity__GroupI__0E6E26BF",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClubLeader",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubId = table.Column<int>(type: "int", nullable: false),
                    ClubAccountId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ClubLead__3214EC072CC72BEA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClubLeader_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClubLeader_ClubAccount",
                        column: x => x.ClubAccountId,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GroupAccount",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClubAccountId = table.Column<int>(type: "int", nullable: false),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GroupAcc__3214EC07F1356B79", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupAccount_ClubAccount",
                        column: x => x.ClubAccountId,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GroupAccount_Groups",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "News",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__News__3214EC07242D967D", x => x.Id);
                    table.ForeignKey(
                        name: "FK_News_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_News_Event",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_News_Type",
                        column: x => x.TypeId,
                        principalTable: "TypeOfNews",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_News_User",
                        column: x => x.CreatedBy,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ActivityDetail",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AssignedTo = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Activity__3214EC0753291ED2", x => x.Id);
                    table.ForeignKey(
                        name: "FK__ActivityD__Activ__0F624AF8",
                        column: x => x.ActivityId,
                        principalTable: "Activity",
                        principalColumn: "ActivityId");
                    table.ForeignKey(
                        name: "FK__ActivityD__Assig__10566F31",
                        column: x => x.AssignedTo,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Calendars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: true),
                    ActivityId = table.Column<int>(type: "int", nullable: true),
                    ActivityEventId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Calendar__3214EC07D1FB2548", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Calendar_ActionEvent",
                        column: x => x.ActivityEventId,
                        principalTable: "ActionInEvent",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Calendar_Activity",
                        column: x => x.ActivityId,
                        principalTable: "Activity",
                        principalColumn: "ActivityId");
                    table.ForeignKey(
                        name: "FK_Calendar_Club",
                        column: x => x.ClubId,
                        principalTable: "Club",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Calendar_Event",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Calendar_User",
                        column: x => x.CreatedBy,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Registration",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserAccountId = table.Column<int>(type: "int", nullable: false),
                    RegisTypeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ClubId = table.Column<int>(type: "int", nullable: true),
                    GroupId = table.Column<int>(type: "int", nullable: true),
                    Motivation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewClubName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StyleId = table.Column<int>(type: "int", nullable: true),
                    ActivityId = table.Column<int>(type: "int", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Registra__3214EC0777E0FF15", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Registration_Activity_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activity",
                        principalColumn: "ActivityId");
                    table.ForeignKey(
                        name: "FK_Registration_Event_EventId",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Registration_RegistrationType",
                        column: x => x.RegisTypeId,
                        principalTable: "RegistrationType",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Registration_UserAccount",
                        column: x => x.UserAccountId,
                        principalTable: "UserAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GroupAction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupId = table.Column<int>(type: "int", nullable: false),
                    EventActionOfClubId = table.Column<int>(type: "int", nullable: true),
                    ActionOfClubId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeadLine = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdateAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GroupAct__3214EC070A1662F1", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupAction_ClubAction",
                        column: x => x.ActionOfClubId,
                        principalTable: "ActivityDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GroupAction_ClubActionEvent",
                        column: x => x.EventActionOfClubId,
                        principalTable: "ClubActionEvent",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GroupAction_Group",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Approval",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestrationId = table.Column<int>(type: "int", nullable: false),
                    ApproveBy = table.Column<int>(type: "int", nullable: false),
                    ApproveAt = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Approval__3214EC0704824730", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Approval_Registration",
                        column: x => x.RestrationId,
                        principalTable: "Registration",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Approval_UserAccount",
                        column: x => x.ApproveBy,
                        principalTable: "UserAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "FileStorages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedBy = table.Column<int>(type: "int", nullable: false),
                    UploadedAt = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "(sysdatetime())"),
                    ActivityId = table.Column<int>(type: "int", nullable: true),
                    ActivityDetailId = table.Column<int>(type: "int", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: true),
                    GroupActionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__FileStor__3214EC072F86781E", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FileStorages_ActivityDetail_ActivityDetailId",
                        column: x => x.ActivityDetailId,
                        principalTable: "ActivityDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FileStorages_GroupAction_GroupActionId",
                        column: x => x.GroupActionId,
                        principalTable: "GroupAction",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_File_Activity",
                        column: x => x.ActivityId,
                        principalTable: "Activity",
                        principalColumn: "ActivityId");
                    table.ForeignKey(
                        name: "FK_File_Event",
                        column: x => x.EventId,
                        principalTable: "Event",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_File_User",
                        column: x => x.UploadedBy,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MemberAction",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccountId = table.Column<int>(type: "int", nullable: false),
                    ActionOfGroupId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    DeadLine = table.Column<DateTime>(type: "datetime2(3)", precision: 3, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Rate = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    ActiveDetailId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__MemberAc__3214EC07C36D3B83", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MemberAction_ActiveDetail",
                        column: x => x.ActiveDetailId,
                        principalTable: "ActivityDetail",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MemberAction_ClubAccount",
                        column: x => x.AccountId,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MemberAction_GroupActionEvent",
                        column: x => x.ActionOfGroupId,
                        principalTable: "GroupAction",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheckInTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Attendan__3214EC071B4C08AA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attendance_Member",
                        column: x => x.MemberId,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Attendance_MemeberAction",
                        column: x => x.ActivityId,
                        principalTable: "MemberAction",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActivityId = table.Column<int>(type: "int", nullable: false),
                    EvaluatorId = table.Column<int>(type: "int", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(3,1)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(sysdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__3214EC07A2754955", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evaluation_Evaluator",
                        column: x => x.EvaluatorId,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evaluation_Member",
                        column: x => x.MemberId,
                        principalTable: "ClubAccount",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evaluation_MemberAction",
                        column: x => x.ActivityId,
                        principalTable: "MemberAction",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "PostInClub",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 1, "ClubLeader" },
                    { 2, 1, "GroupLeader" },
                    { 3, 1, "Member" },
                    { 4, 1, "Collab Member" }
                });

            migrationBuilder.InsertData(
                table: "RegistrationType",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Thành lập câu lạc bộ" },
                    { 2, 1, "Vào câu lạc bộ" },
                    { 3, 1, "Xin tài trợ cho câu lạc bộ" }
                });

            migrationBuilder.InsertData(
                table: "StyleClub",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Nghệ thuật - Văn hóa" },
                    { 2, 1, "Thể thao" },
                    { 3, 1, "Học thuật - Ngôn ngữ" },
                    { 4, 1, "Công nghệ - Kỹ thuật" },
                    { 5, 1, "Kinh doanh - Tài chính" },
                    { 6, 1, "Tình nguyện - Cộng đồng" },
                    { 7, 1, "Khác" }
                });

            migrationBuilder.InsertData(
                table: "TypeActivity",
                columns: new[] { "Id", "Code", "IsActive", "Level", "Name" },
                values: new object[] { 1, "TP01", 1, 0, "Tuyển thành viên CLB" });

            migrationBuilder.InsertData(
                table: "UserAccount",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "IsActive", "LockoutEnabled", "LockoutEnd", "MemberId", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "StaffId", "StudentCode", "StudentId", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1, 0, "3a3f19f8-34bc-4fa9-be5d-4bc6a8878a02", "admin1@fpt.edu.vn", false, "Admin One", 1, false, null, null, "ADMIN1@FPT.EDU.VN", "ADMIN1", null, null, false, null, null, "AD001", null, false, "admin1" },
                    { 2, 0, "b5528de4-02ff-4a97-afd4-a1278f21a6ab", "admin2@fpt.edu.vn", false, "Admin Two", 1, false, null, null, "ADMIN2@FPT.EDU.VN", "ADMIN2", null, null, false, null, null, "AD002", null, false, "admin2" },
                    { 3, 0, "6fcbd988-e12c-4e95-b225-57d9755cdbf8", "manager1@fpt.edu.vn", false, "Manager One", 1, false, null, null, "MANAGER1@FPT.EDU.VN", "MANAGER1", null, null, false, null, null, "MG001", null, false, "manager1" },
                    { 4, 0, "4cf989f3-8e5a-4d33-ba0f-8a79912d5054", "manager2@fpt.edu.vn", false, "Manager Two", 1, false, null, null, "MANAGER2@FPT.EDU.VN", "MANAGER2", null, null, false, null, null, "MG002", null, false, "manager2" },
                    { 5, 0, "621342a4-3dfc-4be4-9dd4-a03ac4654f63", "student1@fpt.edu.vn", false, "Student One", 1, false, null, null, "STUDENT1@FPT.EDU.VN", "STUDENT1", null, null, false, null, null, "ST001", null, false, "student1" },
                    { 6, 0, "40766187-2396-4b9d-b0b1-af89e4c59c63", "student2@fpt.edu.vn", false, "Student Two", 1, false, null, null, "STUDENT2@FPT.EDU.VN", "STUDENT2", null, null, false, null, null, "ST002", null, false, "student2" }
                });

            migrationBuilder.InsertData(
                table: "persons",
                columns: new[] { "id", "address", "CitizenId ", "created_at", "dob", "email", "full_name", "gender", "phone", "status", "updated_at" },
                values: new object[,]
                {
                    { 1, "123 Le Loi, HCM", "012345678901", new DateTime(2021, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 5, 12), "nguyenvana@example.com", "Nguyen Van A", "Male", "0901234567", 1, null },
                    { 2, "45 Nguyen Trai, Ha Noi", "012345678902", new DateTime(2022, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 3, 21), "tranthib@example.com", "Tran Thi B", "Female", "0912345678", 1, null },
                    { 3, "12 Tran Hung Dao, Da Nang", "012345678903", new DateTime(2020, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 8, 10), "levanc@example.com", "Le Van C", "Male", "0923456789", 1, null },
                    { 4, "99 Hai Ba Trung, HCM", "012345678904", new DateTime(2023, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 9, 9), "phamthid@example.com", "Pham Thi D", "Female", "0934567890", 1, null },
                    { 5, "67 Le Duan, Da Nang", "012345678905", new DateTime(2021, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 1, 17), "hoangvane@example.com", "Hoang Van E", "Male", "0945678901", 1, null },
                    { 6, "56 Nguyen Hue, HCM", "012345678906", new DateTime(2022, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 7, 3), "dangthif@example.com", "Dang Thi F", "Female", "0956789012", 1, null },
                    { 7, "34 Phan Dinh Phung, Ha Noi", "012345678907", new DateTime(2020, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 4, 15), "buivang@example.com", "Bui Van G", "Male", "0967890123", 1, null },
                    { 8, "123 Tran Phu, Da Nang", "012345678908", new DateTime(2023, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 11, 22), "ngothih@example.com", "Ngo Thi H", "Female", "0978901234", 1, null },
                    { 9, "78 Dinh Tien Hoang, Ha Noi", "012345678909", new DateTime(2021, 2, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 2, 19), "dovani@example.com", "Do Van I", "Male", "0989012345", 1, null },
                    { 10, "45 Nguyen Van Linh, HCM", "012345678910", new DateTime(2022, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 6, 29), "vuthij@example.com", "Vu Thi J", "Female", "0990123456", 1, null },
                    { 11, "22 Le Lai, Da Nang", "012345678911", new DateTime(2021, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1992, 12, 12), "nguyenvank@example.com", "Nguyen Van K", "Male", "0909876543", 1, null },
                    { 12, "66 Phan Chu Trinh, Ha Noi", "012345678912", new DateTime(2022, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1997, 5, 2), "tranthil@example.com", "Tran Thi L", "Female", "0918765432", 1, null },
                    { 13, "33 Hoang Dieu, HCM", "012345678913", new DateTime(2020, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1994, 8, 25), "levanm@example.com", "Le Van M", "Male", "0927654321", 1, null },
                    { 14, "78 Ba Trieu, Da Nang", "012345678914", new DateTime(2023, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1998, 9, 17), "phamthin@example.com", "Pham Thi N", "Female", "0936543210", 1, null },
                    { 15, "12 Nguyen Thai Hoc, Ha Noi", "012345678915", new DateTime(2021, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1995, 1, 11), "hoangvano@example.com", "Hoang Van O", "Male", "0945432109", 1, null },
                    { 16, "88 Vo Thi Sau, HCM", "012345678916", new DateTime(2022, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1996, 7, 5), "dangthip@example.com", "Dang Thi P", "Female", "0954321098", 1, null },
                    { 17, "34 Ly Thuong Kiet, Ha Noi", "012345678917", new DateTime(2020, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 4, 13), "buivanq@example.com", "Bui Van Q", "Male", "0963210987", 1, null },
                    { 18, "123 Nguyen Cong Tru, Da Nang", "012345678918", new DateTime(2023, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1999, 11, 7), "ngothir@example.com", "Ngo Thi R", "Female", "0972109876", 1, null },
                    { 19, "78 Le Loi, HCM", "012345678919", new DateTime(2021, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1991, 2, 18), "dovans@example.com", "Do Van S", "Male", "0981098765", 1, null },
                    { 20, "45 Tran Quoc Toan, Ha Noi", "012345678920", new DateTime(2022, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateOnly(1993, 6, 15), "vuthit@example.com", "Vu Thi T", "Female", "0990987654", 1, null }
                });

            migrationBuilder.InsertData(
                table: "Club",
                columns: new[] { "Id", "Code", "EndDate", "FileImage", "IsActive", "Name", "StartDate", "StyleId" },
                values: new object[,]
                {
                    { 1, "CLB001", null, null, 1, "CLB Văn hóa nghệ thuật", new DateOnly(2023, 9, 1), 1 },
                    { 2, "CLB002", null, null, 1, "CLB Melody", new DateOnly(2023, 9, 1), 1 },
                    { 3, "CLB003", null, null, 1, "CLB Tiếng Trung", new DateOnly(2023, 9, 1), 3 },
                    { 4, "CLB004", null, null, 1, "CLB Business", new DateOnly(2023, 9, 1), 5 },
                    { 5, "CLB005", null, null, 1, "CLB Tình nguyện – vì cộng đồng iGo", new DateOnly(2023, 9, 1), 6 },
                    { 6, "CLB006", null, null, 1, "CLB Kỹ sư phần mềm Nhật Bản JS", new DateOnly(2023, 9, 1), 4 },
                    { 7, "CLB007", null, null, 1, "CLB Guitar", new DateOnly(2023, 9, 1), 1 },
                    { 8, "CLB008", null, null, 1, "CLB Street Workout", new DateOnly(2023, 9, 1), 2 },
                    { 9, "CLB009", null, null, 1, "Unicamp", new DateOnly(2023, 9, 1), 1 },
                    { 10, "CLB010", null, null, 1, "CLB F-Code", new DateOnly(2023, 9, 1), 4 },
                    { 11, "CLB011", null, null, 1, "CLB Design", new DateOnly(2023, 9, 1), 1 },
                    { 12, "CLB012", null, null, 1, "CLB íSkate", new DateOnly(2023, 9, 1), 2 },
                    { 13, "CLB013", null, null, 1, "CLB Photography", new DateOnly(2023, 9, 1), 1 },
                    { 14, "CLB014", null, null, 1, "CLB No Shy", new DateOnly(2023, 9, 1), 1 },
                    { 15, "CLB015", null, null, 1, "CLB Vovinam", new DateOnly(2023, 9, 1), 2 },
                    { 16, "CLB016", null, null, 1, "Mây Mưa Club", new DateOnly(2023, 9, 1), 1 },
                    { 17, "CLB017", null, null, 1, "Quỹ vỏ chai", new DateOnly(2023, 9, 1), 6 },
                    { 18, "CLB018", null, null, 1, "Đội tuyển bóng đá", new DateOnly(2023, 9, 1), 2 },
                    { 19, "CLB019", null, null, 1, "CLB Sách", new DateOnly(2023, 9, 1), 3 },
                    { 20, "CLB020", null, null, 1, "CLB Bóng chuyền", new DateOnly(2023, 9, 1), 2 }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "ClassName", "GPa", "Intake_year", "Level", "Major_Id", "PersonId", "Status", "Student_no" },
                values: new object[,]
                {
                    { 1, "SE1701", null, 2021, null, null, 1, 1, "STU001" },
                    { 2, "SE1702", null, 2022, null, null, 2, 1, "STU002" },
                    { 3, "SE1703", null, 2020, null, null, 3, 1, "STU003" },
                    { 4, "SE1704", null, 2023, null, null, 4, 1, "STU004" },
                    { 5, "SE1705", null, 2021, null, null, 5, 1, "STU005" },
                    { 6, "SE1706", null, 2022, null, null, 6, 1, "STU006" },
                    { 7, "SE1707", null, 2020, null, null, 7, 1, "STU007" },
                    { 8, "SE1708", null, 2023, null, null, 8, 1, "STU008" },
                    { 9, "SE1709", null, 2021, null, null, 9, 1, "STU009" },
                    { 10, "SE1710", null, 2022, null, null, 10, 1, "STU010" }
                });

            migrationBuilder.InsertData(
                table: "ClubAccount",
                columns: new[] { "Id", "AccountName", "ClubId", "ClubPostId", "IsActive", "UserAccountId" },
                values: new object[] { 1, null, 1, 2, 1, 3 });

            migrationBuilder.InsertData(
                table: "ClubInfomation",
                columns: new[] { "Id", "ClubId", "Description", "Email", "Facebook", "Instagram", "IsActive", "Link" },
                values: new object[,]
                {
                    { 1, 1, "CLB Văn hóa nghệ thuật là nơi giao lưu, thể hiện tài năng và đam mê nghệ thuật của sinh viên, lan tỏa tinh thần sáng tạo và yêu cái đẹp.", null, null, null, 1, null },
                    { 2, 2, "CLB Melody mang đến không gian âm nhạc đầy cảm xúc, nơi sinh viên cùng nhau chia sẻ và lan tỏa tình yêu với giai điệu.", null, null, null, 1, null },
                    { 3, 3, "CLB Tiếng Trung giúp sinh viên học hỏi, giao lưu văn hóa và nâng cao khả năng ngôn ngữ Trung Hoa trong môi trường thân thiện.", null, null, null, 1, null },
                    { 4, 4, "CLB Business là sân chơi dành cho những bạn yêu thích kinh doanh, phát triển kỹ năng lãnh đạo, đàm phán và khởi nghiệp.", null, null, null, 1, null },
                    { 5, 5, "CLB Tình nguyện iGo là nơi những trái tim nhân ái cùng chung tay vì cộng đồng, mang yêu thương đến mọi miền.", null, null, null, 1, null },
                    { 6, 6, "CLB Kỹ sư phần mềm Nhật Bản (JS) hướng tới đào tạo kỹ năng lập trình, văn hóa làm việc và tư duy công nghệ chuẩn Nhật Bản.", null, null, null, 1, null },
                    { 7, 7, "CLB Guitar quy tụ những tâm hồn yêu nhạc, cùng nhau học tập, biểu diễn và lan tỏa đam mê âm thanh mộc mạc của đàn guitar.", null, null, null, 1, null },
                    { 8, 8, "CLB Street Workout thúc đẩy tinh thần rèn luyện thể chất, xây dựng lối sống khỏe mạnh và năng động qua các bài tập ngoài trời.", null, null, null, 1, null },
                    { 9, 9, "Unicamp là môi trường năng động nơi sinh viên được thực hành kỹ năng tổ chức sự kiện, teamwork và phát triển bản thân toàn diện.", null, null, null, 1, null },
                    { 10, 10, "CLB F-Code là mái nhà chung của sinh viên yêu thích lập trình, cùng nhau học hỏi, chia sẻ và sáng tạo ra những sản phẩm công nghệ mới.", null, null, null, 1, null },
                    { 11, 11, "CLB Design là nơi hội tụ những người yêu cái đẹp, đam mê thiết kế và sáng tạo ra những sản phẩm mang đậm dấu ấn cá nhân.", null, null, null, 1, null },
                    { 12, 12, "CLB íSkate lan tỏa tinh thần thể thao, cá tính và tự do qua bộ môn trượt patin – nơi tuổi trẻ thể hiện phong cách riêng.", null, null, null, 1, null },
                    { 13, 13, "CLB Photography giúp sinh viên nắm bắt khoảnh khắc, học hỏi kỹ năng nhiếp ảnh và chia sẻ góc nhìn nghệ thuật qua ống kính.", null, null, null, 1, null },
                    { 14, 14, "CLB No Shy là nơi giúp sinh viên tự tin, phá bỏ rào cản bản thân, rèn luyện kỹ năng giao tiếp và biểu đạt cảm xúc.", null, null, null, 1, null },
                    { 15, 15, "CLB Vovinam góp phần giữ gìn và phát huy tinh hoa võ thuật Việt Nam, rèn luyện thể lực, tinh thần kỷ luật và lòng tự tôn dân tộc.", null, null, null, 1, null },
                    { 16, 16, "Mây Mưa Club mang phong cách hài hước, nơi sinh viên giao lưu, sáng tạo và thể hiện sự vui nhộn trong các hoạt động ngoại khóa.", null, null, null, 1, null },
                    { 17, 17, "Quỹ vỏ chai khuyến khích tái chế, bảo vệ môi trường và lan tỏa ý thức sống xanh trong cộng đồng sinh viên.", null, null, null, 1, null },
                    { 18, 18, "Đội tuyển bóng đá là nơi rèn luyện kỹ năng, tinh thần đồng đội và ý chí chiến thắng cho sinh viên yêu thể thao vua.", null, null, null, 1, null },
                    { 19, 19, "CLB Sách lan tỏa niềm đam mê đọc, học hỏi và chia sẻ tri thức, khơi dậy tinh thần ham học hỏi trong sinh viên.", null, null, null, 1, null },
                    { 20, 20, "CLB Bóng chuyền là nơi kết nối những người yêu thể thao, rèn luyện sức khỏe và tinh thần đoàn kết qua từng trận đấu hấp dẫn.", null, null, null, 1, null }
                });

            migrationBuilder.InsertData(
                table: "Groups",
                columns: new[] { "Id", "ClubId", "Code", "EndDate", "IsActive", "LeaderId", "Name", "StartDate" },
                values: new object[,]
                {
                    { 1, 1, "GRP001", null, 1, null, "Ban Truyền thông", new DateOnly(2023, 9, 1) },
                    { 2, 1, "GRP002", null, 1, null, "Ban Sự kiện", new DateOnly(2023, 9, 1) },
                    { 3, 1, "GRP003", null, 1, null, "Ban Nhân sự", new DateOnly(2023, 9, 1) },
                    { 4, 1, "GRP004", null, 1, null, "Ban Tài chính", new DateOnly(2023, 9, 1) },
                    { 5, 1, "GRP005", null, 1, null, "Ban Văn nghệ", new DateOnly(2023, 9, 1) }
                });

            migrationBuilder.InsertData(
                table: "GroupAccount",
                columns: new[] { "Id", "ClubAccountId", "GroupId", "IsActive" },
                values: new object[] { 1, 1, 2, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_ActionInEvent_EventId",
                table: "ActionInEvent",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Activity_ClubId",
                table: "Activity",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Activity_CreatedBy",
                table: "Activity",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Activity_GroupId",
                table: "Activity",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Activity_TypeId",
                table: "Activity",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityDetail_ActivityId",
                table: "ActivityDetail",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivityDetail_AssignedTo",
                table: "ActivityDetail",
                column: "AssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_Approval_ApproveBy",
                table: "Approval",
                column: "ApproveBy");

            migrationBuilder.CreateIndex(
                name: "IX_Approval_RestrationId",
                table: "Approval",
                column: "RestrationId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_ActivityId",
                table: "Attendances",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_MemberId",
                table: "Attendances",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Calendars_ActivityEventId",
                table: "Calendars",
                column: "ActivityEventId");

            migrationBuilder.CreateIndex(
                name: "IX_Calendars_ActivityId",
                table: "Calendars",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_Calendars_ClubId",
                table: "Calendars",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Calendars_CreatedBy",
                table: "Calendars",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Calendars_EventId",
                table: "Calendars",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_UserId",
                table: "ChatMessage",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Club_StyleId",
                table: "Club",
                column: "StyleId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubAccount_ClubId",
                table: "ClubAccount",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubAccount_ClubPostId",
                table: "ClubAccount",
                column: "ClubPostId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubAccount_UserAccountId",
                table: "ClubAccount",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubActionEvent_ActionEventId",
                table: "ClubActionEvent",
                column: "ActionEventId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubActionEvent_ClubEventId",
                table: "ClubActionEvent",
                column: "ClubEventId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubEvent_ClubId",
                table: "ClubEvent",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubEvent_EventId",
                table: "ClubEvent",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubInfomation_ClubId",
                table: "ClubInfomation",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubLeader_ClubAccountId",
                table: "ClubLeader",
                column: "ClubAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ClubLeader_ClubId",
                table: "ClubLeader",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_ActivityId",
                table: "Evaluation",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_EvaluatorId",
                table: "Evaluation",
                column: "EvaluatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluation_MemberId",
                table: "Evaluation",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Event_StyleEventID",
                table: "Event",
                column: "StyleEventID");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorages_ActivityDetailId",
                table: "FileStorages",
                column: "ActivityDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorages_ActivityId",
                table: "FileStorages",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorages_EventId",
                table: "FileStorages",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorages_GroupActionId",
                table: "FileStorages",
                column: "GroupActionId");

            migrationBuilder.CreateIndex(
                name: "IX_FileStorages_UploadedBy",
                table: "FileStorages",
                column: "UploadedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAccount_ClubAccountId",
                table: "GroupAccount",
                column: "ClubAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAccount_GroupId",
                table: "GroupAccount",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAction_ActionOfClubId",
                table: "GroupAction",
                column: "ActionOfClubId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAction_EventActionOfClubId",
                table: "GroupAction",
                column: "EventActionOfClubId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupAction_GroupId",
                table: "GroupAction",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Groups_ClubId",
                table: "Groups",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorClubs_ClubId",
                table: "InvestorClubs",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorClubs_InvestorId",
                table: "InvestorClubs",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorEvents_EventId",
                table: "InvestorEvents",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestorEvents_InvestorId",
                table: "InvestorEvents",
                column: "InvestorId");

            migrationBuilder.CreateIndex(
                name: "IX_Log_UserAccountId",
                table: "Log",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAction_AccountId",
                table: "MemberAction",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAction_ActionOfGroupId",
                table: "MemberAction",
                column: "ActionOfGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberAction_ActiveDetailId",
                table: "MemberAction",
                column: "ActiveDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_News_ClubId",
                table: "News",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_News_CreatedBy",
                table: "News",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_News_EventId",
                table: "News",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_News_TypeId",
                table: "News",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_ActivityId",
                table: "Registration",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_EventId",
                table: "Registration",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_RegisTypeId",
                table: "Registration",
                column: "RegisTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Registration_UserAccountId",
                table: "Registration",
                column: "UserAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Staff_person_id",
                table: "Staff",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "IX_Students_PersonId",
                table: "Students",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "UserAccount",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccount_StaffId",
                table: "UserAccount",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAccount_StudentId",
                table: "UserAccount",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "UserAccount",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approval");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "Calendars");

            migrationBuilder.DropTable(
                name: "ChatMessage");

            migrationBuilder.DropTable(
                name: "ClubInfomation");

            migrationBuilder.DropTable(
                name: "ClubLeader");

            migrationBuilder.DropTable(
                name: "Evaluation");

            migrationBuilder.DropTable(
                name: "FileStorages");

            migrationBuilder.DropTable(
                name: "GroupAccount");

            migrationBuilder.DropTable(
                name: "InvestorClubs");

            migrationBuilder.DropTable(
                name: "InvestorEvents");

            migrationBuilder.DropTable(
                name: "KnowledgeItem");

            migrationBuilder.DropTable(
                name: "Log");

            migrationBuilder.DropTable(
                name: "News");

            migrationBuilder.DropTable(
                name: "Registration");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "MemberAction");

            migrationBuilder.DropTable(
                name: "Investors");

            migrationBuilder.DropTable(
                name: "TypeOfNews");

            migrationBuilder.DropTable(
                name: "RegistrationType");

            migrationBuilder.DropTable(
                name: "GroupAction");

            migrationBuilder.DropTable(
                name: "ActivityDetail");

            migrationBuilder.DropTable(
                name: "ClubActionEvent");

            migrationBuilder.DropTable(
                name: "Activity");

            migrationBuilder.DropTable(
                name: "ActionInEvent");

            migrationBuilder.DropTable(
                name: "ClubEvent");

            migrationBuilder.DropTable(
                name: "TypeActivity");

            migrationBuilder.DropTable(
                name: "ClubAccount");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Event");

            migrationBuilder.DropTable(
                name: "PostInClub");

            migrationBuilder.DropTable(
                name: "UserAccount");

            migrationBuilder.DropTable(
                name: "Club");

            migrationBuilder.DropTable(
                name: "StyleEvent");

            migrationBuilder.DropTable(
                name: "Staff");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "StyleClub");

            migrationBuilder.DropTable(
                name: "persons");
        }
    }
}
