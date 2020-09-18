using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CompletePinResetDTO
    {
        public AnswerDTO Answer { get; set; }
        public NewPinDTO NewPin { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (!Answer.IsValid(out sourceModel))
            {
                return false;
            }

            if (!NewPin.IsValid(out sourceModel))
            {
                return false;
            }

            return true;
        }
    }
}
