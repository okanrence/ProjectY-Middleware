using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class NewPinDTO
    {
        public string Pin { get; set; }
        public string ConfirmPin { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(Pin) || !(Pin.Equals(ConfirmPin)))
            {
                problemSource = "New Pin";
                return false;
            }
            return true;
        }
    }
}
