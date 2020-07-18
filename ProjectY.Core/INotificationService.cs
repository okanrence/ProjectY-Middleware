using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{

    public interface INotificationService
    {
        Task SendSMSAsync(string phoneNumber, string message, string accountNumber = null);
        Task SendEmailAsync(string emailAddress, string message);
    }

}
