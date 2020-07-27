using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
   public class NameEnquiryRequest : BaseRequest
    {
        public string AccountNumber { get; set; }
        public string BankCode { get; set; }
        public NameEnquiryRequest(string countryId, string accountNumber) : base(countryId)
        {
            AccountNumber = accountNumber;
        }
    }
}
