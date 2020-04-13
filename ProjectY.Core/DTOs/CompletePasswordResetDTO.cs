using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompletePasswordResetDTO
    {
        public QuestionDTO Question { get; set; }
        public PasswordDTO ResetPassword { get; set; }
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
            if (string.IsNullOrEmpty(ResetPassword.Password) || !(ResetPassword.Password.Equals(ResetPassword.ConfirmPassword)))
            {
                sourceModel = "Password";
                return false;
            }

            if (string.IsNullOrEmpty(Question.QuestionReference))
            {
                sourceModel = "Secret Question Reference";
                return false;
            }
            if (string.IsNullOrEmpty(Question.Question))
            {
                sourceModel = "Secret Question Answer";
                return false;
            }
            
            return true;
        }
    }
}
