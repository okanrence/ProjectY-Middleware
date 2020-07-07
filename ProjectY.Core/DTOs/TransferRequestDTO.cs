using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class TransferRequestDTO
    {
        public string SourceAccountId { get; set; }
        public string DestinationAccountId { get; set; }
        public string DestinationAccountName { get; set; }
        public decimal Amount { get; set; }
        public string Narration { get; set; }
        public string ClientReference { get; set; }
        public string DestinationBankCode { get; set; }
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(SourceAccountId))
            {
                problemSource = "Source account number";
                return false;
            }
            if (string.IsNullOrEmpty(DestinationAccountId))
            {
                problemSource = "Destination account number";
                return false;
            }
            if (SourceAccountId.Any(c => !char.IsDigit(c)))
            {
                problemSource = "Source account number must be numeric";
                return false;
            }
            if (DestinationAccountId.Any(c => !char.IsDigit(c)))
            {
                problemSource = "Destination account number must be numeric";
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
            if (Narration.Any(c => char.IsPunctuation(c)) || Narration.Any(c => char.IsSymbol(c)))
            {
                problemSource = "Narration: Special characters not allowed";
                return false;
            }
            if (string.IsNullOrEmpty(ClientReference))
            {
                problemSource = "Client Reference";
                return false;
            }
            if (string.IsNullOrEmpty(DestinationBankCode))
            {
                problemSource = "Destination Bank Code";
                return false;
            }
            if (string.Equals(DestinationAccountId, SourceAccountId))
            {
                problemSource = "destination";
                return false;
            }
            return true;
        }
    }
}
