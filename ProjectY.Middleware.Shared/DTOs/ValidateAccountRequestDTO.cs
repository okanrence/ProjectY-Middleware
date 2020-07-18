using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ValidateAccountRequestDTO : CardValidationDTO
    {
        public string AccountNumber { get; set; }

        public new bool IsValid(out string sourceModel)
        {
            if (string.IsNullOrEmpty(AccountNumber) || !IsNumber(AccountNumber))
            {
                sourceModel = "Account Number";
                return false;
            }

            return base.IsValid(out sourceModel);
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
