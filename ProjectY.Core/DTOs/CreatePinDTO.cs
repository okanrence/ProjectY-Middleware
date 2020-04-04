using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CreatePinDTO
    {
        public string PhoneNumber { get; set; }
        public string Pin { get; set; }
        public string ConfirmPin { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number";
                return false;
            }

            if (string.IsNullOrEmpty(Pin) || !(Pin.Equals(ConfirmPin)))
            {
                sourceModel = "Pin";
                return false;
            }

            return true;
        }
    }
}
