using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BeneficiaryTransferRequestDTO
    {
        public string SourceAccountNumber { get; set; }
        public string BeneficiaryReference { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string ClientReference { get; set; }
        public string Pin { get; set; }
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(SourceAccountNumber))
            {
                problemSource = "Source account number";
                return false;
            }
            if (string.IsNullOrEmpty(BeneficiaryReference))
            {
                problemSource = "Beneficiary Reference";
                return false;
            }
            if (Amount <= 0)
            {
                problemSource = "Amount";
                return false;
            }
            if (string.IsNullOrEmpty(Narration))
            {
                problemSource = "Narration";
                return false;
            }
            //if (Narration.Any(c => char.IsPunctuation(c)) || Narration.Any(c => char.IsSymbol(c)))
            //{
            //    problemSource = "Narration: Special characters not allowed";
            //    return false;
            //}
            if (string.IsNullOrEmpty(ClientReference))
            {
                problemSource = "Client Reference";
                return false
                    ;
            }
            if (string.IsNullOrEmpty(Pin) || !Pin.Any(c => char.IsNumber(c)))
            {
                problemSource = "Pin";
                return false;
            }

            return true;
        }
    }
}
