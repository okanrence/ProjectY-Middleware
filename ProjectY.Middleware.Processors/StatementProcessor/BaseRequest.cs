using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public abstract class BaseRequest
    {
        public string CountryId { get; set; }
        public string RequestId { get; set; }

        public BaseRequest(string countryId)
        {
            CountryId = countryId;
        }
    }
}
