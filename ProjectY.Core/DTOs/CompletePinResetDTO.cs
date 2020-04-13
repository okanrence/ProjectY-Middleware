using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompletePinResetDTO
    {
        public QuestionDTO Question { get; set; }
        public PinDTO ResetPin { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(ResetPin.Pin) || !(ResetPin.Pin.Equals(ResetPin.ConfirmPin)))
            {
                sourceModel = "Pin";
                return false;
            }

            if (string.IsNullOrEmpty(Question.QuestionReference))
            {
                sourceModel = "Secret Question Reference";
                return false;
            }
            if (string.IsNullOrEmpty(Question.Question))
            {
                sourceModel = "Secret Question Answer";
                return false;
            }

            return true;
        }
    }
}
