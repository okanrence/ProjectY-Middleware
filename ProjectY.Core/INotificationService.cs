using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{

    public interface INotificationService
    {
        Task SendOtp(string phoneNumber, string message, string accountNumber = null);

        Task SendNotification(User User, NotificationType notificationType, NotificationMode notificationMode);

    }

}
