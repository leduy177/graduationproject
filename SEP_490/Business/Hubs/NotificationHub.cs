using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Business.Hubs
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            // prefer NameIdentifier, fall back to "sub" if tokens come from other IdPs
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Context.User?.FindFirstValue("sub");

            if (!string.IsNullOrEmpty(userId))
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{userId}");

            var roles = Context.User?.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                ?? Enumerable.Empty<string>();

            foreach (var r in roles)
                await Groups.AddToGroupAsync(Context.ConnectionId, $"role:{r}");

            // helpful for quick sanity check from client
            await Clients.Caller.SendAsync("connected", new
            {
                connectionId = Context.ConnectionId,
                user = Context.User?.Identity?.Name,
                roles = roles.ToArray()
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? ex)
        {
            var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? Context.User?.FindFirstValue("sub");

            if (!string.IsNullOrEmpty(userId))
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user:{userId}");

            var roles = Context.User?.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                ?? Enumerable.Empty<string>();

            foreach (var r in roles)
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"role:{r}");

            await base.OnDisconnectedAsync(ex);
        }

        public Task Ping(string msg) => Clients.Caller.SendAsync("pong", new { ok = true, msg });
    }
}
