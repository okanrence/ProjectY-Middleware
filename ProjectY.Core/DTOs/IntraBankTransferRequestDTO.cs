using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class IntraBankTransferRequestDTO
    {
        public string Pin { get; set; }
        public string SourceAccountNumber { get; set; }
        public string DestinationAccountNumber { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string ClientReference { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }
            if (string.IsNullOrEmpty(SourceAccountNumber))
            {
                problemSource = "Source account number";
                return false;
            }
            if (string.IsNullOrEmpty(DestinationAccountNumber))
            {
                problemSource = "Destination account number";
            }
            if (Amount <= 0)
            {
                problemSource = "Amount";
            }
            if (string.IsNullOrEmpty(Narration))
            {
                problemSource = "Narration";
            }
            if(Narration.Any(c => char.IsPunctuation(c)) || Narration.Any(c => char.IsSymbol(c)))
            {
                problemSource = "Narration: Special character or punctuation";
            }
            if (string.IsNullOrEmpty(ClientReference))
            {
                problemSource = "Client Reference";
            }
            return true;
        }
    }
}
