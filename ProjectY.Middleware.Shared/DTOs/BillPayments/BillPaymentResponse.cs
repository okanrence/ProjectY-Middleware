using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BillPaymentResponse
    {
        public decimal Amount { get; set; }
        public string ProductName { get; set; }
        public string BillerName { get; set; }
        public string SourceAccountNumber { get; set; }
        public string CustomerId { get; set; }
        public string CustomerMobile { get; set; }
        public string CustomerEmail { get; set; }
        public string PaymentDate { get; set; }
        public string Status { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (Amount <= 0)
            {
                problemSource = "Amount";
            }
            if (string.IsNullOrEmpty(BillerName))
            {
                problemSource = "Biller Name";
                return false;
            }
            if (string.IsNullOrEmpty(ProductName))
            {
                problemSource = "Product Name";
                return false;
            }

            return true;
        }
    }
}
