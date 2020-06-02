using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.BankService
{
    public class BankServiceSettings
    {
        public string BaseAddress { get; set; }
        public string NameEnquiryPath { get; set; }
        public string LocalTransferPath { get; set; }
        public string AppId { get; set; }
        public string AppKey { get; set; }
        public string AccountDetailsPath { get; set; }
        public string CustomerAccountsPath { get; set; }
        public string CustomerDetailsPath { get; set; }
        public int Timeout { get; set; }
    }
}
