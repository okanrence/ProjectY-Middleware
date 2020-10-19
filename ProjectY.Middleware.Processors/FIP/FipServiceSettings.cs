using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.FIP
{
    public class FipServiceSettings
    {
        public string Url { get; set; }
        public int ChannelID { get; set; }
        public string TraceID { get; set; }
        public bool UseTestBankCodes { get; set; }
    }
}
