using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompletePasswordResetDTO
    {
        public AnswerDTO Answer { get; set; }
        public NewPasswordDTO NewPassword { get; set; }
        public string Username { get; set; }
        public string PhoneNumber { get; set; }
        public string DeviceId { get; set; }
        public string OTP { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number";
                return false;
            }
            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "DeviceId";
                return false;
            }
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP";
                return false;
            }

            if (!NewPassword.IsValid(out sourceModel))
            {
                return false;
            }

            if (!Answer.IsValid(out sourceModel))
            {
                return false;
            }

            return true;
        }
    }
}
