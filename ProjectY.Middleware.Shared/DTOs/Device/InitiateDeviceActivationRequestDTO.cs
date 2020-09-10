using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class InitiateDeviceActivationRequestDTO 
    {
        public string UserName { get; set; }
        public string DeviceId { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(UserName))
            {
                problemSource = "User Name";
                return false;
            }
            if (string.IsNullOrEmpty(DeviceId))
            {
                problemSource = "Device Id";
                return false;
            }
            return true;
        }
    }
}
