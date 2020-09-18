using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class AnswerDTO
    {
        public string QuestionReference { get; set; }
        public string Answer { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(QuestionReference))
            {
                problemSource = "Question Reference";
                return false;
            }
            if (string.IsNullOrEmpty(Answer))
            {
                problemSource = "Answer";
                return false;
            }
            return true;
        }
    }
}
