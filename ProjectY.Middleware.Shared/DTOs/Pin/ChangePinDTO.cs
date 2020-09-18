using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ChangePinDTO
    {
        public string OldPin { get; set; }
        public NewPinDTO NewPin { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(OldPin))
            {
                sourceModel = "Old Pin";
                return false;
            }
            if (OldPin.Equals(NewPin.Pin))
            {
                sourceModel = "New Pin is same as old pin";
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
