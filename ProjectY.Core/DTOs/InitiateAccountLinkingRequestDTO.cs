using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateAccountLinkingRequestDTO
    {
        public string CardAccountName { get; set; }
        public string CardAccountNumber { get; set; }
        public string CardAccountPhoneNumber { get; set; }
        public string CardPanPrefix { get; set; }
        public string CardPanSurfix { get; set; }
        public string CardPin { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;
            if (string.IsNullOrEmpty(CardAccountName))
            {
                sourceModel = "Card Account Name";
                return false;
            }
            if (string.IsNullOrEmpty(CardAccountNumber))
            {
                sourceModel = "Card Account Number";
                return false;
            }
            if (string.IsNullOrEmpty(CardAccountPhoneNumber))
            {
                sourceModel = "Card Account Phone Number";
                return false;
            }
            if (string.IsNullOrEmpty(CardPanPrefix) || CardPanPrefix.Length != 6 || !IsNumber(CardPanPrefix))
            {
                sourceModel = "Card PanPrefix";
                return false;
            }
            if (string.IsNullOrEmpty(CardPanSurfix) || CardPanSurfix.Length != 4 || !IsNumber(CardPanSurfix))
            {
                sourceModel = "Card PanSurfix";
                return false;
            }
            if (string.IsNullOrEmpty(CardPin))
            {
                sourceModel = "Card Pin";
                return false;
            }
            return true;
        }

        public bool IsNumber(string stringNumber)
        {
            var result = int.TryParse(stringNumber, out int number);
            if (!result)
            {
                return false;
            }
            return true;
        }
    }
}
