using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompletePasswordResetDTO
    {
        public string QuestionReference { get; set; }
        public string SecretQuestionAnswer { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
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
            if (string.IsNullOrEmpty(NewPassword) || !(NewPassword.Equals(ConfirmNewPassword)))
            {
                sourceModel = "Password";
                return false;
            }

            if (SecretQuestionAnswer == null)
            {
                sourceModel = "Secret Question Answer";
                return false;
            }
            
            return true;
        }
    }
}
