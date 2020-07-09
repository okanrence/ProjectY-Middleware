using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.BankService
{
    public class BvnRequest : BaseRequest
    {
        public string AccountNumber { get; set; }

        public BvnRequest(string countryId, string accountNumber) : base(countryId)
        {
            AccountNumber = accountNumber;
        }

    }
}
