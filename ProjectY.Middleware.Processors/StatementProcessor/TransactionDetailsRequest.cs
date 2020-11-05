using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class TransactionDetailsRequest : BaseRequest
    {
        public string TranId { get; set; }
        public string TranDate { get; set; }
        public string AccountNumber { get; set; }

        public TransactionDetailsRequest(string countryId) : base(countryId)
        {
           
        }

    }
}
