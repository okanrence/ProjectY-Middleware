using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Tests
{
    public static class RequestData
    {
        public static InitiateOnboardingDTO initiateOnboarding()
        {
            var initiateOnboarding = new InitiateOnboardingDTO()
            {
                FirstName = "Olanrewaju",
                LastName = "Okanrende",
                MiddleName = "O",
                PhoneNumber = "08029034598",
                DeviceId = "ABCD123456",
                DeviceModel = "Nokia",
                SourceIsBvn = false
            };

            return initiateOnboarding;
        }

        public static CompleteOnboardingDTO completeOnboarding()
        {
            var dob = Convert.ToDateTime("2000-04-10");
            var NewPassword = new NewPasswordDTO()
            {
                Password = "test@123",
                ConfirmPassword = "test@123"
            };

            SecretQuestionDTO[] secretQuestions = new SecretQuestionDTO[2];
            secretQuestions[0] = new SecretQuestionDTO { Question = "What is my name", Answer = "tester" };
            secretQuestions[1] = new SecretQuestionDTO { Question = "What is my first car", Answer = "mercedes" };

            var initiateOnboarding = new CompleteOnboardingDTO()
            {
                PhoneNumber = "08029034598",
                EmailAddress = "tester@gmail.com",
                DateOfBirth = dob,
                Gender = "Male",
                Title = "Mr.",
                OTP = "123456",
                NewPassword = NewPassword,
                SecretQuestions = secretQuestions,
                DeviceId = "ABCD123456",
                DeviceModel = "Nokia",
            };

            return initiateOnboarding;
        }
    }
}
