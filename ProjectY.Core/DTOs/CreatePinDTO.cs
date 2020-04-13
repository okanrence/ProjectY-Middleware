using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CreatePinDTO
    {
        public PinDTO CreatePin { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(CreatePin.Pin) || !(CreatePin.Pin.Equals(CreatePin.ConfirmPin)))
            {
                sourceModel = "Pin";
                return false;
            }

            return true;
        }
    }
}
