using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ExternalTransferDTO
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
        public string Reference { get; set; }
    }
}
