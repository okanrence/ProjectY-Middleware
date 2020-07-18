using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class AccountExclusionRequestDTO
    {
        public string AccountNumber { get; set; }
        public AnswerDTO Answer { get; set; }
        public bool IsValid(out string sourceModel)
        {
            if (string.IsNullOrEmpty(AccountNumber))
            {
                sourceModel = "AccountNumber";
                return false;
            }


            if (!Answer.IsValid(out sourceModel))
            {
                return false;
            }

            return true;
        }
    }
}
