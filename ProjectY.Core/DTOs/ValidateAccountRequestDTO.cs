using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ValidateAccountRequestDTO : BaseCardDTO
    {
        public string AccountNumber { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (!BaseIsValid(out sourceModel))
            {
                return false;
            }
            if (string.IsNullOrEmpty(AccountNumber))
            {
                sourceModel = "Account Number";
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
