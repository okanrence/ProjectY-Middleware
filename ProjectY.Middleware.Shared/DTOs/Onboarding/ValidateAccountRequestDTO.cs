using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ValidateAccountRequestDTO : CardValidationDto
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
           return long.TryParse(stringNumber, out long number);
        }
    }
}
