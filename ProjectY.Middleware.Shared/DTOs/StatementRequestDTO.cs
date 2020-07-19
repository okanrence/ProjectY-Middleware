using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
   public class StatementRequestDTO : DateRangeDTO
    {
        public string AccountNumber { get; set; }
        public new bool IsValid(out string problemSource)
        {

            if (string.IsNullOrEmpty(AccountNumber))
            {
                problemSource = "Account Number";
                return false;
            }

            return base.IsValid(out problemSource);
        }
    }
}
