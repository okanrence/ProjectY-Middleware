using Dapper;
using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class NotificationContentDAO : BaseConnection, INotificationContentDAO
    {
        public NotificationContentDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<NotificationContent> Find(NotificationType notificationType, NotificationMode notificationMode)
        {
            return await _dbConnection.QueryFirstOrDefaultAsync<NotificationContent>("Select * from NotificationContent where NotificationType = @NotificationType and NotificationMode = @NotificationMode and IsActive = 1",
                                                                     new NotificationContent { NotificationType = notificationType, NotificationMode = notificationMode });
        }

        public async Task<IEnumerable<NotificationContent>> GetAll()
        {
            return await _dbConnection.QueryAsync<NotificationContent>("Select * from NotificationContent where IsActive = 1");
        }
    }
}

