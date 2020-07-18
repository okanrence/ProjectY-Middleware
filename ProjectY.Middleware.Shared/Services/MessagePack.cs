using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Services
{

    public class MessagePack
    {
        public MessagePack(string defaultMessage)
        {
            DefaultMessage = defaultMessage;
        }
        public string DefaultMessage { get; set; }
        public IDictionary<string, string> Mappings { get; set; }
        public IDictionary<OtpPurpose, string> NotificationMessages { get; set; }

    }
}
