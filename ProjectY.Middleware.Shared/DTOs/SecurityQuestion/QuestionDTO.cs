using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class QuestionDTO
    {
        public string QuestionReference { get; set; }
        public string Question { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(QuestionReference))
            {
                problemSource = "Question Reference";
                return false;
            }
            if (string.IsNullOrEmpty(Question))
            {
                problemSource = "Question";
                return false;
            }
            return true;
        }
    }
}
