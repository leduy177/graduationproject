using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IChatSessionService
    {
        Task<ChatSession> CreateSessionAsync(int? userId, string title, string? guestSessionId);
        Task<List<ChatSession>> GetUserSessionsAsync(int? userId, string? guestSessionId);
        Task<bool> DeleteSessionAsync(int id, int? userId);
        Task<ChatSession> GetOrCreateActiveSessionAsync(int? userId, string? guestSessionId);
        Task<ChatSession?> GetByIdAsync(int id);
    }
}
