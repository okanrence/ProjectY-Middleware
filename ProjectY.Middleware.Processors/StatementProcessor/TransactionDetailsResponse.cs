using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class TransactionDetailsResponse : BaseResponse
    {
        public string SourceAccountNumber { get; set; }
        public string DestinationAcountNumber { get; set; }
        public string DestinationAccountName { get; set; }
        public decimal Amount { get; set; }
        public DateTime TranDate { get; set; }
        public string Narration { get; set; }
        public string ReferenceNumber { get; set; }
    }
}
