using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BillPayments
{
    public class BillPaymentSettings
    {
       
        public string BaseUrl { get; set; }
        public string ApiKey { get; set; }
        public string TerminalId { get; set; }
    }
}
