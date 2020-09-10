using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class VerifyAccountRequestDTO
    {
        public string AccountNumber { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(AccountNumber))
            {
                sourceModel = "Account Number";
                return false;
            }

            return true;
        }
    }
}
