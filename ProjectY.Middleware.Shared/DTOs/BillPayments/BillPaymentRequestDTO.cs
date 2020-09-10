using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BillPaymentRequestDTO
    {
        public decimal Amount { get; set; }
        public string PaymentCode { get; set; }
        public string Reference { get; set; }
        public string SourceAccountNumber { get; set; }
        public string CustomerId { get; set; }
        public string CustomerMobile { get; set; }
        public string CustomerEmail { get; set; }
        public string Narration { get; set; }

    }
}
