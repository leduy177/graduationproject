using Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface IChatHistoryService
    {
        Task SaveMessageAsync(int? userId, int sessionId, string role, string message);
        Task<List<ChatMessage>> GetHistoryAsync(int? userId, int sessionId);
        Task<bool> DeleteChatByIdAsync(int id);
        Task DeleteHistoryAsync(int? userId, int sessionId);
        Task<ChatMessage> AddChatAsync(int? userId, int sessionId, string role, string message);
    }
}
