using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Tests
{
    public static class RequestData
    {
        public static InitiateOnboardingRequestDTO initiateOnboarding()
        {
            var questions = new SecretQuestionDTO[] { 
            new SecretQuestionDTO{Question = "My name", Answer = "John"},
            new SecretQuestionDTO{Question = "My position", Answer="Team leader"}
            };

            var initiateOnboarding = new InitiateOnboardingRequestDTO()
            {
                Username = "tester1",
                NewPassword = new NewPasswordDTO
                {
                    Password = "Tester@123",
                    ConfirmPassword = "Tester@123"
                },
                SecretQuestions = questions,
                Bvn = "22200000001",
                FirstName = "John",
                LastName = "Doe1",
                MiddleName = "OA.",
                PhoneNumber = "08000000001",
                EmailAddress = "john1@doe.com",
                DateOfBirth = "01-May-1956",
                Gender = "Male",
                Title = "Mr",
                IsExistingCustomer = true,
                DeviceId = "ABCD123456",
                AccountNumber = "01232091827",

            };

            return initiateOnboarding;
        }

        public static CompleteOnboardingDTO completeOnboarding()
        {
            var initiateOnboarding = new CompleteOnboardingDTO()
            {
                // PhoneNumber = "08029034598",

                DeviceId = "ABCD123456",
                DeviceModel = "Nokia",
                Username = "test1"
            };

            return initiateOnboarding;
        }

        public static LoginRequestDTO LoginRequest()
        {
            var loginRequestDTO = new LoginRequestDTO()
            {
                DeviceId = "ABCD123456",
                Username = "09012345632",
                Password = "Test123"
            };
            return loginRequestDTO;
        }
    }
}
