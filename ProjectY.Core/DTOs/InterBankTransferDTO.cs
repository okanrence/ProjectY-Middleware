using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ExternalBankTransferDTO
    {
        public string SourceAccountNumber { get; set; }
        public string SourceAccountName { get; set; }
        public string SourceAccountSolId { get; set; }
        public decimal Amount { get; set; }
        public string SourceAccountCif { get; set; }
        public string Narration { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryAccountNumber { get; set; }
        public string BeneficiaryBankCode { get; set; }
        public long Reference { get; set; }
    }
}
