using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.SmsService
{
    public class SmsRequest
    {
        public string RequestId { get; set; }
        public string AccountNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Message { get; set; }
        public string ChannelId { get; set; }
        public string ChannelKey { get; set; }
        public string CountryId { get; set; }
    }
}
