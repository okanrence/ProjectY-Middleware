using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class IntraBankTransferRequest : BaseRequest
    {
        public IntraBankTransferRequest(string countryId) : base(countryId)
        {
            IsCustomerInduced = "Y";
        }

        public string SourceAccountNumber { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string Narration { get; set; }
        public string ClientReferenceId { get; set; }
        public decimal Amount { get; set; }
        public string IsCustomerInduced { get; }
    }
}
