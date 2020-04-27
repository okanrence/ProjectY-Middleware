using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class FundWalletRequestDTO
    {
        public string SourceAccountNumber { get; set; }
        public string Amount { get; set; }
        public string TransactionPin { get; set; }
        public string Narration { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(SourceAccountNumber))
            {
                sourceModel = "Source AccountNumber";
                return false;
            }
            if (!decimal.TryParse(Amount, out decimal amountResult))
            {
                sourceModel = "Amount";
                return false;
            }
            if (amountResult <= 0)
            {
                sourceModel = "Amount";
                return false;
            }
            if (!int.TryParse(TransactionPin, out int pinResult))
            {
                sourceModel = "Transaction Pin";
                return false;
            }
            if (string.IsNullOrEmpty(Narration))
            {
                sourceModel = "Narration";
                return false;
            }
            if (Narration.Any(c => char.IsSymbol(c)) || Narration.Any(c => char.IsPunctuation(c)))
            {
                sourceModel = "Narration - Special Character";
                return false;
            }
            return true;
        }
    }
}
