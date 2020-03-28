using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompleteOnboardingRequestDTO
    {
        public string BVN { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public string OTP { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string Pin { get; set; }
        public string ConfirmPin { get; set; }
        public SecretQuestion[] SecretQuestions { get; set; }
        public bool RequestBodyIsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            var verifyPassword = IsPasswordValid(Password);

            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number is empty or null";
                return false;
            }
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP is empty or null";
                return false;
            }
            if (string.IsNullOrEmpty(Password))
            {
                sourceModel = "Password is empty or null";
                return false;
            }
            if (string.IsNullOrEmpty(ConfirmPassword))
            {
                sourceModel = "Comfrim Password is empty or null";
                return false;
            }
            if (string.IsNullOrEmpty(verifyPassword) == false)
            {
                sourceModel = verifyPassword;
                return false;
            }
            if (IsValuesMatched(Password, ConfirmPassword) == false)
            {
                sourceModel = "Password and Confirm Password mismatch.";
            }
            if (string.IsNullOrEmpty(Pin))
            {
                sourceModel = "Pin is empty or null";
                return false;
            }
            if (string.IsNullOrEmpty(ConfirmPin))
            {
                sourceModel = "Confirm Pin is empty or null";
                return false;
            }
            if (IsValuesMatched(Pin, ConfirmPin) == false)
            {
                sourceModel = "Pin and Confirm Pin mismatch.";
                return false;
            }
            if (IsNumberRangerValid(6, 6, Pin) != true)
            {
                sourceModel = "Pin must be a 6 digit combination.";
                return false;
            }
            if (SecretQuestions == null || SecretQuestions.Length != 2)
            {
                sourceModel = "Enter two security questions and answers.";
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

        //Compares the passwords or pins inputed to see if the both match...

        public bool IsValuesMatched(string firstValue, string secondValue)
        {
            var result = string.Equals(firstValue, secondValue);
            return result;
        }

        //Validate that the pin inputed is digits and equal to 6 digits...
        public bool IsNumberRangerValid(int? minRange, int? maxRange, string valueToMatch)
        {
            string regExpression = @"^[0-9]{" + minRange + "," + maxRange + "}$";
            Match match = Regex.Match(valueToMatch, regExpression);
            return match.Success;
        }

        //Verify that the password meets the required combination requirements.
        public string IsPasswordValid(string password)
        {
            var result = string.Empty;

            string regExpression = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*?&])[A-Za-z\d$@$!%*?&]{8,}";
            Match match = Regex.Match(password, regExpression);

            if (password.Length < 8 || match.Success != true)
            {
                result = "The password must be a combination of atleast 8 Alphanumeric and special characters.";
            }
            return result;
        }
    }

}
