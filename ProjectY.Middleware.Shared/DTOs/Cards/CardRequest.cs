using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CardRequest
    {
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public string Pin { get; set; }
        public CardType CardType { get; set; }
        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;
            if (string.IsNullOrEmpty(AccountNumber))
            {
                problemSource = "Account Number";
                return false;
            }

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }

            if (string.IsNullOrEmpty(BranchCode))
            {
                problemSource = "Branch Code";
                return false;
            }
            if (!Enum.IsDefined(typeof(CardType), CardType))
            {
                problemSource = "Card Type";
                return false;
            }
            return true;
        }

    }

}
