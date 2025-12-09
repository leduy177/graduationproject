using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class Update1311_v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "KnowledgeItem",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "3a3f19f8-34bc-4fa9-be5d-4bc6a8878a02");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "b5528de4-02ff-4a97-afd4-a1278f21a6ab");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 3,
                column: "ConcurrencyStamp",
                value: "6fcbd988-e12c-4e95-b225-57d9755cdbf8");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 4,
                column: "ConcurrencyStamp",
                value: "4cf989f3-8e5a-4d33-ba0f-8a79912d5054");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 5,
                column: "ConcurrencyStamp",
                value: "621342a4-3dfc-4be4-9dd4-a03ac4654f63");

            migrationBuilder.UpdateData(
                table: "UserAccount",
                keyColumn: "Id",
                keyValue: 6,
                column: "ConcurrencyStamp",
                value: "40766187-2396-4b9d-b0b1-af89e4c59c63");
        }
    }
}
