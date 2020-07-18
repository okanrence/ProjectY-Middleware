using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BeneficiaryBillPayment
    {
        public decimal Amount { get; set; }
        public string BenefciaryReference { get; set; }
        public string ClientReference { get; set; }
        public string SourceAccountNumber { get; set; }
        public string Pin { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(SourceAccountNumber))
            {
                problemSource = "Source account number";
                return false;
            }
           
            if (Amount <= 0)
            {
                problemSource = "Amount";
            }
           
            if (string.IsNullOrEmpty(ClientReference))
            {
                problemSource = "Client Reference";
            }
            return true;
        }
    }
}
