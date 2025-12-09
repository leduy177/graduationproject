using Business.Hubs;
using Business.IServices;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IHubContext<NotificationHub> _hub;
        public NotificationService(IHubContext<NotificationHub> hub) => _hub = hub;

        public Task NotifyUserAsync(int userId, string eventName, object payload)
            => _hub.Clients.Group($"user:{userId}").SendAsync(eventName, payload);

        public Task NotifyRoleAsync(string role, string eventName, object payload)
            => _hub.Clients.Group($"role:{role}").SendAsync(eventName, payload);

        public Task NotifyAllAsync(string eventName, object payload)
            => _hub.Clients.All.SendAsync(eventName, payload);
    }
}
