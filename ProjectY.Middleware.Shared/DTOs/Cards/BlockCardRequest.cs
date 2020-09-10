using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BlockCardRequest
    {
        public string CardPrefix { get; set; }
        public string CardSuffix { get; set; }
        public string AccountNumber { get; set; }
        public string Pin { get; set; }
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;
            if (string.IsNullOrEmpty(AccountNumber))
            {
                problemSource = "Account Number";
                return false;
            }

            if (string.IsNullOrEmpty(CardPrefix))
            {
                problemSource = "Card Prefix";
                return false;
            }

            if (string.IsNullOrEmpty(CardSuffix))
            {
                problemSource = "Card Suffix";
                return false;
            }

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }

            return true;
        }
    }
}
