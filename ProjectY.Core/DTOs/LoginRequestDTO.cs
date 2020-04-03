using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class LoginRequestDTO
    {
        public string DeviceId { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number";
                return false;
            }
            if (string.IsNullOrEmpty(Password))
            {
                sourceModel = "Password";
                return false;
            }
            return true;
        }
    }
}
