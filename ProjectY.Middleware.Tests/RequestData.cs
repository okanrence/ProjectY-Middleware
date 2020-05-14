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
                AccountNumber = "01232091827",
                IsExistingCustomer = true,
                EmailAddress = "jane@doe.com",
                DateOfBirth = "22-May-1779",
                Gender = "Male",
                Username = "user1",
                Title = "Mr"

            };

            return initiateOnboarding;
        }

        public static CompleteOnboardingDTO completeOnboarding()
        {
            var NewPassword = new NewPasswordDTO()
            {
                Password = "Test@123",
                ConfirmPassword = "Test@123"
            };

            SecretQuestionDTO[] secretQuestions = new SecretQuestionDTO[2];
            secretQuestions[0] = new SecretQuestionDTO { Question = "What is my name", Answer = "tester" };
            secretQuestions[1] = new SecretQuestionDTO { Question = "What is my first car", Answer = "mercedes" };

            var initiateOnboarding = new CompleteOnboardingDTO()
            {
                PhoneNumber = "08029034598",
                NewPassword = NewPassword,
                SecretQuestions = secretQuestions,
                DeviceId = "ABCD123456",
                DeviceModel = "Nokia",
            };

            return initiateOnboarding;
        }

        public static LoginRequestDTO LoginRequest()
        {
            var loginRequestDTO = new LoginRequestDTO()
            {
                DeviceId = "ABCD123456",
                PhoneNumber = "09012345632",
                Password = "Test123"
            };
            return loginRequestDTO;
        }
    }
}
