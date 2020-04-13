using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ChangePinDTO
    {
        public string OldPin { get; set; }
        public PinDTO ChangePin { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(OldPin))
            {
                sourceModel = "Old Pin";
                return false;
            }
            if (OldPin.Equals(ChangePin.Pin))
            {
                sourceModel = "New Pin is same as old pin";
                return false;
            }
            if (string.IsNullOrEmpty(ChangePin.Pin) || !(ChangePin.Pin.Equals(ChangePin.ConfirmPin)))
            {
                sourceModel = "New Pin";
                return false;
            }
            return true;
        }
    }
}
