using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class InitiateOnboardingRequestDTO
    {
        public string Username { get; set; }
        public NewPasswordDTO NewPassword { get; set; }
        public SecretQuestionDTO[] SecretQuestions { get; set; }
        public string Bvn { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public bool IsExistingCustomer { get; set; }
        public string DeviceId { get; set; }
        public string AccountNumber { get; set; }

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
                sourceModel = "PhoneNumber";
                return false;
            }
            if (LastName?.Length > 50 || LastName?.Length < 2)
            {
                sourceModel = "LastName";
                return false;
            }
            if (FirstName?.Length > 50 || FirstName?.Length < 2)
            {
                sourceModel = "FirstName";
                return false;
            }
            //if (string.IsNullOrEmpty(EmailAddress) || !IsEmailPatternMatched(EmailAddress))
            //{
            //    sourceModel = "Email Address";
            //    return false;
            //}
            if (!IsExistingCustomer && string.IsNullOrEmpty(Bvn))
            {
                sourceModel = "BVN";
                return false;
            }
            if (IsExistingCustomer && string.IsNullOrEmpty(AccountNumber))
            {
                sourceModel = "AccountNumber";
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

        private bool IsEmailPatternMatched(string email)
        {
            //var pattern = @"/^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6}$/";
            var pattern = @"^((\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*)\s*[,]{0,1}\s*)+$";
            var regex = new Regex(pattern, RegexOptions.IgnoreCase);
            return regex.IsMatch(email);
        }
    }
}
