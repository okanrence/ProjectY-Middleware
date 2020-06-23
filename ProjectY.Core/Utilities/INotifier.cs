using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{

    public interface INotifier
    {
        Task SendSMSAsync(string phoneNumber, string message, string accountNumber = null);
        Task SendEmailAsync(string emailAddress, string message);
    }

}
