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
    public class ChatHistoryService : IChatHistoryService
    {
        private readonly SepV2Context _context;

        public ChatHistoryService(SepV2Context context)
        {
            _context = context;
        }

        public async Task SaveMessageAsync(int? userId, int sessionId, string role, string message)
        {
            var chat = new ChatMessage
            {
                UserId = userId,
                SessionId = sessionId,
                Role = role,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(chat);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ChatMessage>> GetHistoryAsync(int? userId, int sessionId)
        {
            return await _context.ChatMessages
                .Include(x => x.User)
                .Where(x => x.SessionId == sessionId)
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> DeleteChatByIdAsync(int id)
        {
            var chat = await _context.ChatMessages.FindAsync(id);
            if (chat == null) return false;

            _context.ChatMessages.Remove(chat);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteHistoryAsync(int? userId, int sessionId)
        {
            // Lấy session có kèm theo messages
            var session = await _context.ChatSessions
                .Include(s => s.Messages)
                .FirstOrDefaultAsync(s => s.Id == sessionId && (userId == null || s.UserId == userId));

            if (session == null)
                return;

            // Xoá tất cả messages của session
            _context.ChatMessages.RemoveRange(session.Messages);

            // Xoá luôn bản ghi session
            _context.ChatSessions.Remove(session);

            // Lưu thay đổi
            await _context.SaveChangesAsync();
        }

        public async Task<ChatMessage> AddChatAsync(int? userId, int sessionId, string role, string message)
        {
            var chat = new ChatMessage
            {
                UserId = userId,
                SessionId = sessionId,
                Role = role,
                Message = message,
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(chat);
            await _context.SaveChangesAsync();
            return chat;
        }
    }

}
