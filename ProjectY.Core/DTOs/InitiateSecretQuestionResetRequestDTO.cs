using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateSecretQuestionResetRequestDTO
    {
        public string DeviceId { get; set; }
        public string CardPanPrefix { get; set; }
        public string CardPanSuffix { get; set; }
        public string CardPin { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(CardPanPrefix) || CardPanPrefix.Length != 6 || !CardPanPrefix.Any(c => char.IsDigit(c)))
            {
                sourceModel = "Card Pan Prefix";
                return false;
            }
            if (string.IsNullOrEmpty(CardPanSuffix) || CardPanSuffix.Length != 6 || !CardPanSuffix.Any(c => char.IsDigit(c)))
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
