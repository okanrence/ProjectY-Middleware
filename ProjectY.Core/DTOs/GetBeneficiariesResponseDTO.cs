using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class GetBeneficiariesResponseDTO
    {
        public string BeneficiaryAccountName { get; set; }
        public string BeneficiaryAccountId { get; set; }
        public string BeneficiaryReference { get; set; }
    }
}
