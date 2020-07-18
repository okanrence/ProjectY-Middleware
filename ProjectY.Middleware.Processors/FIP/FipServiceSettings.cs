using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.FIP
{
    public class FipServiceSettings
    {
        public string Url { get; set; }
        public int ChannelID { get; set; }
        public int Timeout { get; set; }
        public string TraceID { get; set; }
        public decimal BankCommission { get; set; }
        public decimal NIBSSCommission { get; set; }
        public decimal NIBSSVAT { get; set; }
        public decimal BankVAT { get; set; }
        public string IncomeAccountNumber { get; set; }
    }
}
