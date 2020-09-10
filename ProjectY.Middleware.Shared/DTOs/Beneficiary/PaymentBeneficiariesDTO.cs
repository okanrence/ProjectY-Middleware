using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class PaymentBeneficiariesDTO
    {
        public string ProductCode { get; set; }
        public long BillerId { get; set; }
        public string BillerName { get; set; }
        public string ProductName { get; set; }
        public string BeneficiaryReference { get; set; }
    }
}
