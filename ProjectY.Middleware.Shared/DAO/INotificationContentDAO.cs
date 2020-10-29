using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface INotificationContentDAO : IBaseConnection
    {
        Task<IEnumerable<NotificationContent>> GetAll();
    }
}
