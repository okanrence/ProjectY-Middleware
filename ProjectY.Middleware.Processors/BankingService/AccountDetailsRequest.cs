using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class AccountDetailsRequest : BaseRequest
    {
        public string AccountNumber { get; set; }

        public AccountDetailsRequest(string countryId, string accountNumber) : base(countryId)
        {
            AccountNumber = accountNumber;
        }

    }
}
