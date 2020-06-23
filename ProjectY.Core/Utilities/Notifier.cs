using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public class Notifier : INotifier
    {
        private readonly ISmsProvider _smsProvider;
        private readonly IEmailSender _emailSender;

        public Notifier(ISmsProvider smsProvider, IEmailSender emailSender)
        {
            _smsProvider = smsProvider;
            _emailSender = emailSender;
        }
        public async Task SendEmailAsync(string emailAddress, string message)
        {
            await _emailSender.SendEmailAsync(emailAddress, "Test", message);
        }

        public async Task SendSMSAsync(string phoneNumber, string message, string accountNumber = null)
        {
            await _smsProvider.SendSMSAsync(phoneNumber, message, accountNumber);

        }
    }
}
