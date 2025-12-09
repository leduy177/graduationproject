using AutoMapper;
using Business.DTOs.ChatMessage;
using Business.IServices;
using Microsoft.AspNetCore.Mvc;
using Model.Models;

namespace SEP490_WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chat;
        private readonly IChatHistoryService _history;
        private readonly IChatSessionService _session;
        private readonly IMapper _mapper;

        public ChatController(
            IChatService chat,
            IChatHistoryService history,
            IChatSessionService session,
            IMapper mapper)
        {
            _chat = chat;
            _history = history;
            _session = session;
            _mapper = mapper;
        }

        
        [HttpPost("session/create")]
        public async Task<IActionResult> CreateSession([FromBody] CreateSessionDto dto)
        {
            int? userId = GetUserId();
            string? guestSession = Request.Cookies["chat_session"];

            if (guestSession == null)
            {
                guestSession = Guid.NewGuid().ToString();
                Response.Cookies.Append("chat_session", guestSession,
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(7) });
            }

            var session = await _session.CreateSessionAsync(userId, dto.Title, guestSession);
            return Ok(session);
        }

        [HttpGet("session/list")]
        public async Task<IActionResult> GetSessions()
        {
            int? userId = GetUserId();
            var guestSession = Request.Cookies["chat_session"];
            var sessions = await _session.GetUserSessionsAsync(userId, guestSession);
            return Ok(sessions);
        }

        // ✅ Hỏi & lưu lịch sử (tự xử lý user hoặc guest)
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatRequest req)
        {
            int? userId = GetUserId();
            string? guestSession = Request.Cookies["chat_session"];
            if (guestSession == null)
            {
                guestSession = Guid.NewGuid().ToString();
                Response.Cookies.Append("chat_session", guestSession,
                    new CookieOptions { Expires = DateTimeOffset.UtcNow.AddDays(7) });
            }

            var activeSession = await _session.GetOrCreateActiveSessionAsync(userId, guestSession);
            var answer = await _chat.AskAsync(req.Question);

            await _history.SaveMessageAsync(userId, activeSession.Id, "user", req.Question);
            await _history.SaveMessageAsync(userId, activeSession.Id, "assistant", answer);

            return Ok(new { question = req.Question, answer, sessionId = activeSession.Id });
        }

        [HttpGet("history/{sessionId}")]
        public async Task<IActionResult> GetHistory(int sessionId)
        {
            int? userId = GetUserId();
            var chats = await _history.GetHistoryAsync(userId, sessionId);
            var result = _mapper.Map<List<ChatHistoryDto>>(chats);
            return Ok(result);
        }


        [HttpDelete("history/{sessionId}")]
        public async Task<IActionResult> DeleteHistory(int sessionId)
        {
            int? userId = GetUserId();
            await _history.DeleteHistoryAsync(userId, sessionId);
            return Ok(new { message = "🧹 Đã xóa toàn bộ lịch sử của cuộc hội thoại." });
        }
        [HttpDelete("session/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            int? userId = GetUserId();
            var success = await _session.DeleteSessionAsync(id, userId);

            if (!success)
                return NotFound(new { message = "Không tìm thấy hoặc không có quyền xoá session." });

            return Ok(new { message = "🧹 Đã xoá hoàn toàn cuộc hội thoại và các đoạn chat liên quan." });
        }

        private int? GetUserId()
        {
            var claimId = User?.FindFirst("id")?.Value
                ?? User?.FindFirst("nameid")?.Value
                ?? User?.FindFirst("sub")?.Value
                ?? User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(claimId) ? null : int.Parse(claimId);
        }
        // ✅ 🔹 NEW: Sử dụng 1 session cụ thể để chat (ví dụ sessionId = 1)
        [HttpPost("ask/{sessionId}")]
        public async Task<IActionResult> AskInSession(int sessionId, [FromBody] ChatRequest req)
        {
            int? userId = GetUserId();
            string? guestSession = Request.Cookies["chat_session"];

            // Kiểm tra session hợp lệ
            var session = await _session.GetByIdAsync(sessionId);
            if (session == null)
                return NotFound(new { message = $"Không tìm thấy session ID = {sessionId}" });

            var answer = await _chat.AskAsync(req.Question);

            await _history.SaveMessageAsync(userId, session.Id, "user", req.Question);
            await _history.SaveMessageAsync(userId, session.Id, "assistant", answer);

            return Ok(new
            {
                question = req.Question,
                answer,
                sessionId = session.Id,
                title = session.Title
            });
        }
    }

    public class ChatRequest
    {
        public string Question { get; set; } = string.Empty;
    }

    public class CreateSessionDto
    {
        public string Title { get; set; } = "Cuộc trò chuyện mới";
    }
}
