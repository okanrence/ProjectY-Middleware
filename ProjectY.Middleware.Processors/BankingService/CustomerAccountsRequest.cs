using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class CustomerAccountsRequest : BaseRequest
    {
        public CustomerAccountsRequest(string countryId, string customerId) : base(countryId)
        {
            CustomerId = customerId;
        }
        public string CustomerId { get; set; }

    }
}
