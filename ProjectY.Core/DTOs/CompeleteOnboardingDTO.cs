using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompleteOnboardingDTO
    {
        public string BVN { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public string OTP { get; set; }
        public PasswordDTO CreatePassword { get; set; }
        public SecretQuestionDTO[] SecretQuestions { get; set; }
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }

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
            if (string.IsNullOrEmpty(DeviceModel))
            {
                sourceModel = "Device Model";
                return false;
            }
            if (DateOfBirth == null)
            {
                sourceModel = "Date of Birth.";
                return false;
            }
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP";
                return false;
            }
            if (string.IsNullOrEmpty(CreatePassword.Password) || !(CreatePassword.Password.Equals(CreatePassword.ConfirmPassword)))
            {
                sourceModel = "Password";
                return false;
            }
                            
            if (SecretQuestions == null || SecretQuestions.Length != 2)
            {
                sourceModel = "Secret Question";
                return false;
            }

            foreach (var question in SecretQuestions)
            {
                if (!question.IsValid(out sourceModel))
                {
                    return false;
                }
            }
            return true;
        }

       
    }

}
