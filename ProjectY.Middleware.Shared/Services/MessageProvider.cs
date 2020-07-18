using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Services
{
    public class MessageProvider : IMessageProvider
    {

        readonly IMessagePackProvider _provider;

        public MessageProvider(IMessagePackProvider provider)
        {
            _provider = provider;
        }

        public string GetMessage(string code)
        {
            var bundle = _provider.GetPack();
            if (bundle == null)
            {
                throw new Exception("Invalid language configuration");
            }
            if (bundle.Mappings.TryGetValue(code, out var message))
            {
                return message;
            }
            return bundle.DefaultMessage;

        }

        public string GetOtpMessage(OtpPurpose otpPurpose)
        {
            var bundle = _provider.GetPack();
            if (bundle == null)
            {
                throw new Exception("Invalid language configuration");
            }
            if (!bundle.NotificationMessages.TryGetValue(otpPurpose, out var message))
            {
                throw new KeyNotFoundException($"No message found for the specified key - {otpPurpose.ToString()}");
            }
            return message;
        }
    }
}
