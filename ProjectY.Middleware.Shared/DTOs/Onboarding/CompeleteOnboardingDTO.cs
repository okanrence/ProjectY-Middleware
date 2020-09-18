using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CompleteOnboardingDTO
    {
        public string Username { get; set; }
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }
        public DocumentDTO Signature { get; set; }

        public bool IsValid(out string sourceModel)
        {
            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "DeviceId";
                return false;
            }
            if (string.IsNullOrEmpty(DeviceModel))
            {
                sourceModel = "Device Model";
                return false;
            }
            if (string.IsNullOrEmpty(Username))
            {
                sourceModel = "Username";
                return false;
            }
            if (!Signature.IsValid(out sourceModel))
            {
                return false;
            }

            return true;
        }

       
    }

}
