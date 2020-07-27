using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class CustomerDetailsRequest : BaseRequest
    {
        public string AccountNumber { get; set; }

        public CustomerDetailsRequest(string countryId, string accountNumber) : base(countryId)
        {
            AccountNumber = accountNumber;
        }

    }
}
