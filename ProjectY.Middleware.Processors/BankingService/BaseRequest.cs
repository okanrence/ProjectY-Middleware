using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class BaseRequest
    {
        public string CountryId { get; set; }
        public string RequestId { get; set; }

        public BaseRequest(string countryId)
        {
            CountryId = countryId;
        }
    }
}
