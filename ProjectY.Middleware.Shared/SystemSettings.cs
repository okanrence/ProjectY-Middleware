using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared
{
    public class SystemSettings
    {

        public int CodeLength { get; set; }
        public int OtpDuration { get; set; }
        public int MinPasswordLength { get; set; }
        public int MinimumAgeLimit { get; set; }
        public int MaximumLoginAttempt { get; set; }
        public string[] PermittedProductCodeTypes { get; set; }
        public string[] PermittedCurrencies { get; set; }
        public string CountryId { get; set; }
        public string SignatureDirectory { get; set; }
        public string DocumentDirectory { get; set; }
        public string SelfieDirectory { get; set; }
        public string FbnBankCode { get; set; }
        public int StatementOffset { get; set; }
        public int DeviceCount { get; set; }
        public int DefaultCacheExpirySecconds { get; set; }
        public string FirstContactEmail { get; set; }

    }
}
