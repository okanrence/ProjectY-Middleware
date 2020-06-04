using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class AccountRequestDTO
    {
        public string AccountNumber { get; set; }
        public string DestinationBankCode { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(AccountNumber) || AccountNumber.Any(c => char.IsDigit(c) == false))
            {
                sourceModel = "Account Number";
                return false;
            }
            if (string.IsNullOrEmpty(DestinationBankCode))
            {
                sourceModel = "Destination Bank Code";
                return false;
            }

            return true;
        }
    }
}
