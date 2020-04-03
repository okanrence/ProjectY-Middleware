using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompleteOnboardingDTO
    {
        private readonly IValidators _validators;

        public CompleteOnboardingDTO(IValidators validators)
        {
            _validators = validators;
        }

        public string BVN { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public string OTP { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Pin { get; set; }
        public string ConfirmPin { get; set; }
        public SecretQuestionDTO[] SecretQuestions { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            var validDOB = _validators.IsValidDOB(DateOfBirth);

            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number";
                return false;
            }
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP";
                return false;
            }
            if (string.IsNullOrEmpty(Password) || !(Password.Equals(ConfirmPassword)))
            {
                sourceModel = "Password";
                return false;
            }
            
            if (string.IsNullOrEmpty(Pin) || !(Pin.Equals(ConfirmPin)))
            {
                sourceModel = "Pin";
                return false;
            }

            if (!string.IsNullOrEmpty(validDOB))
            {
                sourceModel = validDOB;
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
