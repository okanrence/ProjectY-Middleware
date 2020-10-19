using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BlockCardRequest
    {
        public string CardPan { get; set; }
        public string TransactionPin { get; set; }
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;
            if (string.IsNullOrEmpty(CardPan))
            {
                problemSource = "Card Pan";
                return false;
            }

            if (string.IsNullOrEmpty(TransactionPin))
            {
                problemSource = "Transaction Pin";
                return false;
            }

            return true;
        }
    }
}
