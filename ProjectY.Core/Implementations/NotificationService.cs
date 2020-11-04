using Org.BouncyCastle.Math.EC.Rfc7748;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public class NotificationService : INotificationService
    {
        private readonly ISmsProcessor _smsProvider;
        private readonly IEmailProcessor _emailSender;
        private readonly INotificationContentDAO _notificationContentDAO;
        private IEnumerable<NotificationContent> _notificationContent;

        public NotificationService(ISmsProcessor smsProvider, IEmailProcessor emailSender, INotificationContentDAO notificationContentDAO)
        {
            _smsProvider = smsProvider;
            _emailSender = emailSender;
            _notificationContentDAO = notificationContentDAO;
            GetContent();
        }

        private void GetContent()
        {
            _notificationContent =  _notificationContentDAO.GetAll().Result;
        }


        public async Task SendNotification(User user, NotificationType notificationType, NotificationMode notificationMode)
        {
            var content = _notificationContent.FirstOrDefault(x => x.NotificationType == notificationType && x.NotificationMode == notificationMode);
            if (content == null)
            {
                return;
            }

            var contentString = new StringBuilder(content.MessageBody);
            if (content.NotificationMode == NotificationMode.Email)
            {
                if (!string.IsNullOrEmpty(user.EmailAddress))
                {
                    contentString = contentString.Replace("{Firstname}", user.FirstName);
                    await _emailSender.SendEmailAsync(user.EmailAddress, content.NotificationSubject, contentString.ToString(), content.TemplateName);
                }
            }
            else
            {
                await _smsProvider.SendSMSAsync(user.PhoneNumber, content.MessageBody, user.AccountNumber);
            }
        }

      

        public async Task SendOtp(string phoneNumber, string message,string accountNumber = null)
        {
                await _smsProvider.SendSMSAsync(phoneNumber, message, accountNumber);

        }

    }
}
