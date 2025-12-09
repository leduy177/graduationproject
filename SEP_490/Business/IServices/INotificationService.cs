using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.IServices
{
    public interface INotificationService
    {
        Task NotifyUserAsync(int userId, string eventName, object payload);
        Task NotifyRoleAsync(string role, string eventName, object payload);
        Task NotifyAllAsync(string eventName, object payload);
    }
}
