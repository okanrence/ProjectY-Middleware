using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompletePinResetDTO
    {
        public string QuestionReference { get; set; }
        public string SecretQuestionAnswer { get; set; }
        public string NewPin { get; set; }
        public string ConfirmNewPin { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(NewPin) || !(NewPin.Equals(ConfirmNewPin)))
            {
                sourceModel = "Pin";
                return false;
            }

            if (SecretQuestionAnswer == null)
            {
                sourceModel = "Secret Question Answer";
                return false;
            }

            return true;
        }
    }
}
