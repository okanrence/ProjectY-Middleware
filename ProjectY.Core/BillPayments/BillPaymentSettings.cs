using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core
{
    public class BillPaymentSettings
    {
        public string TerminalId { get; set; }
        public string BaseUrl { get; set; }
        public string ApiKey { get; set; }
    }
}
