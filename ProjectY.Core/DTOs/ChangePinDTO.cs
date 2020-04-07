using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ChangePinDTO
    {
        public string OldPin { get; set; }
        public string NewPin { get; set; }
        public string ConfirmNewPin { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(OldPin))
            {
                sourceModel = "Old Pin";
                return false;
            }
            if (OldPin.Equals(NewPin))
            {
                sourceModel = "New Pin is same as old pin";
                return false;
            }
            if (string.IsNullOrEmpty(NewPin) || !(NewPin.Equals(ConfirmNewPin)))
            {
                sourceModel = "New Pin";
                return false;
            }
            return true;
        }
    }
}
