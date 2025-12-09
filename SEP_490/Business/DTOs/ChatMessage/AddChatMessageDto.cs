using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs.ChatMessage
{
    public class AddChatMessageDto
    {
        public int? UserId { get; set; }     // ID người dùng (null nếu khách)
        public int SessionId { get; set; }   // ID của phiên chat
        public string Role { get; set; } = "user"; // "user" hoặc "assistant"
        public string Message { get; set; } = string.Empty; // nội dung tin nhắn
    }
}
