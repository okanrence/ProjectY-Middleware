using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompleteOnboardingDTO
    {
        public string Username { get; set; }
        public NewPasswordDTO NewPassword { get; set; }
        public SecretQuestionDTO[] SecretQuestions { get; set; }
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }

        public bool IsValid(out string sourceModel)
        {
            //if (string.IsNullOrEmpty(PhoneNumber))
            //{
            //    sourceModel = "Phone number";
            //    return false;
            //}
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
            
            if (!NewPassword.IsValid(out sourceModel))
            {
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
