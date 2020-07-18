using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankService
{
    public class BankServiceSettings
    {
        public string BaseAddress { get; set; }
        public string AppId { get; set; }
        public string AppKey { get; set; }
        public int Timeout { get; set; }
    }
}
