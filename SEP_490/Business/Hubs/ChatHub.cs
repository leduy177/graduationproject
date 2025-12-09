using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Hubs
{
    public class ChatHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", $"Kết nối thành công: {Context.ConnectionId}");
        }

        // Cho phép client join room theo UserId hoặc SessionId
        public async Task JoinRoom(string roomId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            await Clients.Group(roomId).SendAsync("SystemMessage", $"Người dùng {Context.ConnectionId} đã tham gia phòng {roomId}");
        }

        // Client gửi message (nếu muốn realtime 2 chiều)
        public async Task SendMessage(string roomId, string userName, string message)
        {
            await Clients.Group(roomId).SendAsync("ReceiveMessage", new
            {
                userName,
                message,
                time = DateTime.UtcNow.ToString("HH:mm:ss")
            });
        }
    }
}
