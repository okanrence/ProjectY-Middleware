using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{

    public interface INotifier
    {
        Task SendSMS(string phoneNumber, string message, string accountNumber = null);
        Task SendEmail(string emailAddress, string message);
    }

}
