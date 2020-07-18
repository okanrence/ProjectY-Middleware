using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public class NotificationService : INotificationService
    {
        private readonly ISmsProcessor _smsProvider;
        private readonly IEmailProcessor _emailSender;

        public NotificationService(ISmsProcessor smsProvider, IEmailProcessor emailSender)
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
