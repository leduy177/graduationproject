using Business.IServices;
using Data.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ChatServiceV2 : IChatService
    {
        private readonly SepV2Context _context;
        private readonly IGeminiService _gemini;

        public ChatServiceV2(SepV2Context context, IGeminiService gemini)
        {
            _context = context;
            _gemini = gemini;
        }

        public async Task AddKnowledgeAsync(string title, string content)
        {
            throw new NotImplementedException("KnowledgeItem không còn được sử dụng trong ChatServiceV2.");
        }

        public async Task<string> AskAsync(string question)
        {
            // Danh sách dữ liệu được phép dùng
            var allowedTables = new Dictionary<string, string>();

            // =====================
            // 🔹 CLUB
            // =====================
            allowedTables["Club"] = SafeToText(await _context.Clubs
                .Include(c => c.Style)
                .Select(c => new
                {
                    c.Name,
                    c.Code,
                    c.StartDate,
                    c.EndDate,
                    c.IsActive,
                    Style = c.Style.Name
                })
                .ToListAsync());

            // =====================
            // 🔹 EVENT
            // =====================
            allowedTables["Event"] = SafeToText(await _context.Events
                .Include(e => e.StyleEvent)
                .Select(e => new
                {
                    e.Name,
                    e.Code,
                    e.StartDate,
                    e.EndDate,
                    e.IsActive,
                    StyleEvent = e.StyleEvent.Name
                })
                .ToListAsync());

            // =====================
            // 🔹 EVALUATION (ẩn thông tin người chấm & người được chấm)
            // =====================
    //        allowedTables["Evaluation"] = SafeToText(await _context.Evaluations
    //.Include(ev => ev.Activity)
    //.Select(ev => new
    //{
    //    Activity = ev.Activity.Title,
    //    ev.Comment,
    //    ev.CreatedAt
    //})
    //.ToListAsync());

            // =====================
            // 🔹 ACTIVITY
            // =====================
            allowedTables["Activity"] = SafeToText(await _context.Activities
                .Select(a => new { a.Title, a.Description })
                .ToListAsync());

            // =====================
            // 🔹 NEWS
            // =====================
            allowedTables["News"] = SafeToText(await _context.News
                .Select(n => new { n.Title, n.Content })
                .ToListAsync());

            // =====================
            // 🔹 TYPEACTIVITY
            // =====================
            allowedTables["TypeActivity"] = SafeToText(await _context.TypeActivities
                .Select(t => new { t.Name })
                .ToListAsync());

            // =====================
            // 🔹 TYPEOFNEWS
            // =====================
            allowedTables["TypeOfNews"] = SafeToText(await _context.TypeOfNews
                .Select(t => new { t.Name })
                .ToListAsync());


            // 🧠 PROMPT PHONG PHÚ HƠN
            var sb = new StringBuilder();
            sb.AppendLine("Bạn là **Trợ lý ảo của hệ thống quản lý CLB**.");
            sb.AppendLine("Hãy nói chuyện thân thiện, tự nhiên nhưng chính xác, sử dụng tiếng Việt dễ hiểu.");
            sb.AppendLine("Nếu người dùng hỏi về hoạt động, sự kiện, CLB,... hãy trả lời ngắn gọn nhưng có cảm xúc và ví dụ cụ thể.");
            sb.AppendLine("Không tiết lộ thông tin nhạy cảm, mật khẩu, tài khoản hoặc dữ liệu cá nhân nào.");

            sb.AppendLine("\nDưới đây là dữ liệu tổng hợp (đã được lọc):");
            foreach (var (table, text) in allowedTables)
            {
                if (!string.IsNullOrWhiteSpace(text))
                    sb.AppendLine($"\n### Bảng: {table}\n{text}");
            }

            sb.AppendLine("\n\nCâu hỏi của người dùng:");
            sb.AppendLine(question);

            sb.AppendLine("\nHãy trả lời thật tự nhiên, có thể bao gồm:");
            sb.AppendLine("• Một lời chào ngắn đầu câu.");
            sb.AppendLine("• Nếu là yêu cầu thông tin, tóm tắt dữ liệu liên quan.");
            sb.AppendLine("• Nếu là câu hỏi cảm xúc, hãy phản hồi nhẹ nhàng, có thiện cảm.");
            sb.AppendLine("• Nếu không đủ dữ liệu, hãy nói rõ rằng chưa có thông tin phù hợp.");
            sb.AppendLine("• Nếu phù hợp, gợi ý thêm các hoạt động hoặc sự kiện liên quan.");
            try
            {
                return await _gemini.GenerateAsync(sb.ToString());
            }
            catch (Exception ex)
            {
                return $"Lỗi khi gọi Gemini API: {ex.Message}";
            }
        }

        // =====================
        // 🔸 SafeToText: Convert danh sách dữ liệu thành text readable
        // =====================
        private static string SafeToText(IEnumerable<object> data)
        {
            var sb = new StringBuilder();

            foreach (var item in data)
            {
                if (item == null) continue;

                var props = item.GetType().GetProperties();
                var line = string.Join(" | ", props
                    .Select(p => $"{p.Name}: {p.GetValue(item) ?? "null"}"));

                sb.AppendLine(line);
            }

            return sb.ToString();
        }
    }
}
