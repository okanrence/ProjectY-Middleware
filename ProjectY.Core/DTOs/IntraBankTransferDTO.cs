using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class LocalBankTransferDTO
    {
        public string SourceAccountId { get; set; }
        public string DestinationAccountId { get; set; }
        public string DestinationInstitutionId { get; set; }
        public string Narration { get; set; }
        public decimal Amount { get; set; }
        public string DestinationBranchCode { get; set; }

    }
}
