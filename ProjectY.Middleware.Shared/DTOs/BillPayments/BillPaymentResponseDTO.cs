using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BillPaymentResponseDTO
    {
        public string TransactionRef { get; set; }
        public string PaymentReference { get; set; }
        public int Status { get; set; }
        public string StatusMessage { get; set; }
        public string StatusDescription { get; set; }
        public string PaymentMethodReference { get; set; }
    }
}
