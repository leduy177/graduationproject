using Business.IServices;
using Data.Data;
using Microsoft.EntityFrameworkCore;
using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class ChatSessionService : IChatSessionService
    {
        private readonly SepV2Context _context;

        public ChatSessionService(SepV2Context context)
        {
            _context = context;
        }

        public async Task<ChatSession> CreateSessionAsync(int? userId, string title, string? guestSessionId)
        {
            var session = new ChatSession
            {
                UserId = userId,
                GuestSessionId = guestSessionId,
                Title = title
            };

            _context.ChatSessions.Add(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task<List<ChatSession>> GetUserSessionsAsync(int? userId, string? guestSessionId)
        {
            var query = _context.ChatSessions.AsQueryable();

            if (userId.HasValue)
                query = query.Where(x => x.UserId == userId);
            else if (!string.IsNullOrEmpty(guestSessionId))
                query = query.Where(x => x.GuestSessionId == guestSessionId);

            return await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        public async Task<bool> DeleteSessionAsync(int id, int? userId)
        {
            // Lấy session cần xoá (kèm theo toàn bộ messages)
            var session = await _context.ChatSessions
                .Include(s => s.Messages)
                .FirstOrDefaultAsync(s => s.Id == id && (userId == null || s.UserId == userId));

            if (session == null)
                return false;

            // Xoá toàn bộ tin nhắn liên quan
            if (session.Messages.Any())
                _context.ChatMessages.RemoveRange(session.Messages);

            // Xoá luôn session
            _context.ChatSessions.Remove(session);

            // Ghi thay đổi xuống DB
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ChatSession> GetOrCreateActiveSessionAsync(int? userId, string? guestSessionId)
        {
            var session = await _context.ChatSessions
                .Where(x => (userId.HasValue && x.UserId == userId) ||
                            (!userId.HasValue && x.GuestSessionId == guestSessionId))
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                session = await CreateSessionAsync(userId, "Cuộc trò chuyện mới", guestSessionId);
            }

            return session;
        }
        // 🆕 Thêm hàm này để controller có thể gọi được
        public async Task<ChatSession?> GetByIdAsync(int id)
        {
            return await _context.ChatSessions
                .Include(s => s.Messages)
                .FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
