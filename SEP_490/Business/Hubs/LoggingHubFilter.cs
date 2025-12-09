using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Hubs
{
    public class LoggingHubFilter : IHubFilter
    {
        private readonly ILogger<LoggingHubFilter> _logger;
        public LoggingHubFilter(ILogger<LoggingHubFilter> logger) => _logger = logger;

        public async ValueTask<object?> InvokeMethodAsync(
            HubInvocationContext context, Func<HubInvocationContext, ValueTask<object?>> next)
        {
            try
            {
                return await next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hub method error: {Hub}.{Method}", context.Hub.GetType().Name, context.HubMethodName);
                throw; // để client cũng thấy lỗi
            }
        }

        public Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
        {
            _logger.LogInformation("Hub connected: {ConnectionId}", context.Context.ConnectionId);
            return next(context);
        }

        public Task OnDisconnectedAsync(HubLifetimeContext context, Exception? exception, Func<HubLifetimeContext, Exception?, Task> next)
        {
            _logger.LogInformation(exception, "Hub disconnected: {ConnectionId}", context.Context.ConnectionId);
            return next(context, exception);
        }
    }
}
