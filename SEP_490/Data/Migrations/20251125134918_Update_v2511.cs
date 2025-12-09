using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update_v2511 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KnowledgeItem");

            migrationBuilder.AlterColumn<int>(
                name: "SessionId",
                table: "ChatMessage",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "ChatSession",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatSession", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatSession_UserAccount_UserId",
                        column: x => x.UserId,
                        principalTable: "UserAccount",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "ad39e3e1-8ba3-4b80-9fcd-6d27a5473eaf");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "f8782594-207d-49a6-9be3-bc33673c7b50");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "931f5779-b6d9-46f4-9d13-f372b7c6e1bf");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "a63c9b01-d975-4cc9-ac5d-b89c0d5a6bbc");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "0e763772-23d5-4853-969f-e52a7051d6ed");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "f1280860-6f72-450c-ab55-3d12da62c57c");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_SessionId",
                table: "ChatMessage",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatSession_UserId",
                table: "ChatSession",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessage_ChatSession_SessionId",
                table: "ChatMessage",
                column: "SessionId",
                principalTable: "ChatSession",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessage_ChatSession_SessionId",
                table: "ChatMessage");

            migrationBuilder.DropTable(
                name: "ChatSession");

            migrationBuilder.DropIndex(
                name: "IX_ChatMessage_SessionId",
                table: "ChatMessage");

            migrationBuilder.AlterColumn<string>(
                name: "SessionId",
                table: "ChatMessage",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "KnowledgeItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KnowledgeItem", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "KnowledgeItem",
                columns: new[] { "Id", "Content", "CreatedAt", "Title" },
                values: new object[,]
                {
                    { 1, "Đại học FPT là trường đại học trực thuộc Tập đoàn FPT, đào tạo theo chuẩn quốc tế với định hướng công nghệ, tiếng Anh và kỹ năng mềm toàn diện.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6191), "Giới thiệu FPT University" },
                    { 2, "FPT University hướng tới việc cung cấp nguồn nhân lực toàn cầu về công nghệ thông tin, kinh tế và quản trị, kết nối tri thức với thực tiễn doanh nghiệp.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6306), "Tầm nhìn và sứ mệnh FPTU" },
                    { 3, "FPTU hiện có hơn 20 câu lạc bộ hoạt động trong các lĩnh vực nghệ thuật, thể thao, học thuật và cộng đồng như CLB F-Code, Melody, iGo, Unicamp, Design...", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6307), "Thông tin về các CLB tại FPTU" },
                    { 4, "Sinh viên có thể tham gia CLB thông qua cổng thông tin hoặc sự kiện tuyển thành viên do CLB tổ chức. Hồ sơ cần có thông tin cá nhân và lý do tham gia.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6308), "Hướng dẫn đăng ký CLB" },
                    { 5, "Để thành lập CLB mới, sinh viên cần nộp đơn đăng ký loại 'Thành lập câu lạc bộ' kèm kế hoạch hoạt động, điều lệ, danh sách thành viên và người đại diện.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6309), "Cách thức thành lập CLB mới" },
                    { 6, "Chatbot FPTU được phát triển dựa trên nền tảng Gemini AI, hỗ trợ sinh viên trong việc tra cứu thông tin, đăng ký CLB, hỏi đáp và gợi ý học tập.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6310), "Chatbot AI FPTU" },
                    { 7, "CLB F-Code là câu lạc bộ công nghệ lớn nhất FPTU, nơi sinh viên yêu lập trình học hỏi, tham gia hackathon và xây dựng sản phẩm thực tế.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6312), "F-Code Club" },
                    { 8, "CLB iGo hoạt động trong lĩnh vực thiện nguyện, hỗ trợ cộng đồng, tổ chức các chương trình gây quỹ, giúp đỡ trẻ em và người khó khăn.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6312), "CLB iGo – Tình nguyện" },
                    { 9, "CLB Melody là nơi sinh viên FPTU giao lưu âm nhạc, học đàn, hát, tổ chức biểu diễn tại các sự kiện của trường.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6313), "CLB Melody – Âm nhạc" },
                    { 10, "CLB Design dành cho các bạn đam mê mỹ thuật, thiết kế đồ họa và sáng tạo nội dung. CLB thường xuyên tổ chức workshop, triển lãm và cuộc thi thiết kế.", new DateTime(2025, 11, 13, 4, 22, 39, 792, DateTimeKind.Utc).AddTicks(6314), "CLB Design – Sáng tạo" }
                });

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "379a1687-f359-486b-89f9-a0b32b96d7b3");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "9d6a7b96-eec3-4798-93a1-2d6dd6558a9a");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "de009de0-9d42-47d5-aab2-dd5f980e4d20");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "670e04ae-4468-4383-86f8-df26256e4e97");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "7c052d82-bdff-4c1a-8efd-ac430e5c512d");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "d8cc5d01-e1e5-4b88-8a40-96f16d39769d");
        }
    }
}
