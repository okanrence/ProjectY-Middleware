using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CardValidationDto
    {
        public string CardPanPrefix { get; set; }
        public string CardPanSurfix { get; set; }
        public string CardPin { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(CardPanPrefix) || CardPanPrefix.Length != 6 || !CardPanPrefix.Any(c => char.IsDigit(c)))
            {
                sourceModel = "Card Pan Prefix";
                return false;
            }
            if (string.IsNullOrEmpty(CardPanSurfix) || CardPanSurfix.Length != 4 || !CardPanSurfix.Any(c => char.IsDigit(c)))
            {
                sourceModel = "Card Pan Suffix";
                return false;
            }
            if (string.IsNullOrEmpty(CardPin) || CardPin.Length != 4 || !CardPin.Any(c => char.IsDigit(c)))
            {
                sourceModel = "Card Pin";
                return false;
            }

            return true;
        }
    }
}
