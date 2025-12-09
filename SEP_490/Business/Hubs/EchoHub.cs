using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Hubs
{
    public class EchoHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("demo.event", new { hello = "connected (no-auth hub)" });
            await base.OnConnectedAsync();
        }

        public Task Ping(string msg)
            => Clients.Caller.SendAsync("pong", new { msg, at = DateTime.UtcNow });
    }
}
