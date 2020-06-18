using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Tests
{
    public static class RequestData
    {
        public static InitiateOnboardingRequestDTO initiateOnboardingWithAccount()
        {
            var questions = new SecretQuestionDTO[] { 
            new SecretQuestionDTO{Question = "My name", Answer = "John4"},
            new SecretQuestionDTO{Question = "My position", Answer="Team leader4"}
            };

            var initiateOnboarding = new InitiateOnboardingRequestDTO()
            {
                Username = "Tester1",
                NewPassword = new NewPasswordDTO
                {
                    Password = "Tester1@123",
                    ConfirmPassword = "Tester1@123"
                },
                SecretQuestions = questions,
                Bvn = "22200000004",
                FirstName = "John",
                LastName = "Doe4",
                MiddleName = "OA.",
                PhoneNumber = "08000000002",
                EmailAddress = "john4@doe.com",
                DateOfBirth = "01-May-1956",
                Gender = "Male",
                Title = "Mr",
                IsExistingCustomer = true,
                DeviceId = "ABCD000004",
                AccountNumber = "01232091827",

            };

            return initiateOnboarding;
        }

        public static InitiateOnboardingRequestDTO initiateOnboardingWithOutAccount()
        {
            var questions = new SecretQuestionDTO[] {
            new SecretQuestionDTO{Question = "My name", Answer = "John5"},
            new SecretQuestionDTO{Question = "My position", Answer="Team leader5"}
            };

            var initiateOnboarding = new InitiateOnboardingRequestDTO()
            {
                Username = "Tester5",
                NewPassword = new NewPasswordDTO
                {
                    Password = "Tester5@123",
                    ConfirmPassword = "Tester5@123"
                },
                SecretQuestions = questions,
                Bvn = "22200000005",
                FirstName = "John",
                LastName = "Doe5",
                MiddleName = "OA.",
                PhoneNumber = "08000000003",
                EmailAddress = "john5@doe.com",
                DateOfBirth = "01-May-1956",
                Gender = "Male",
                Title = "Mr",
                IsExistingCustomer = false,
                DeviceId = "ABCD000005",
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
                Username = "maintester1",
                Signature = new DocumentDTO
                {
                    Extension = "png",
                    RawData = "TUFJTlRFU1RFUjE="
                }
            };

            return initiateOnboarding;
        }

        public static LoginRequestDTO LoginRequest()
        {
            var loginRequestDTO = new LoginRequestDTO()
            {
                DeviceId = "ABCD123456",
                Username = "Maintester1",
                Password = "Maintester1@123"
            };
            return loginRequestDTO;
        }

        public static CreatePinDTO addPinRequest()
        {
            var newPin = new CreatePinDTO
            {
                NewPin = new NewPinDTO
                {
                    Pin = "214365",
                    ConfirmPin = "214365"
                }
            };

            return newPin;
        }

        public static ChangePinDTO changePinRequest()
        {
            var changePin = new ChangePinDTO
            {
                OldPin = "214365",
                NewPin = new NewPinDTO
                {
                    Pin = "214366",
                    ConfirmPin = "214366"
                }
            };

            return changePin;
        }

        public static CompletePinResetDTO completePinResetRequest()
        {
            var completePinResetDto = new CompletePinResetDTO {  
                Answer = new AnswerDTO { Answer = "answer", QuestionReference = "questionReference"},
                NewPin = new NewPinDTO { Pin = "214366", ConfirmPin = "214366"}
            };

            return completePinResetDto;
        }

        public static ChangePasswordDTO changePasswordRequest()
        {
            var changePassword = new ChangePasswordDTO
            {
                OldPassword = "Maintester1@123",
                NewPassword = new NewPasswordDTO
                {
                    Password = "Maintester1@124",
                    ConfirmPassword = "Maintester1@124"
                }
            };

            return changePassword;
        }

        public static Otp expiredOtp()
        {
            var expiredOtp = new Otp
            {
                Code = "bB0SPq9/nyQRKJwUthyTk74EU8oikkBBBKQZn/8k7/E=",
                Salt = "3D7o5ZmVW++7rDWpFaXT+G8NDN32pp4hYm7pXuUlR1A=",
                Purpose = OtpPurpose.ONBOARDING,
                PhoneNumber = "08000000002",
                DateCreated = DateTime.Parse("2020-06- 02 12:53:28.483"),
                IsActive = true
            };

            return expiredOtp;
        }

        public static TransferRequestDTO selfTransfer()
        {
            var selfTransfer = new TransferRequestDTO
            {
                SourceAccountId = "01232091827",
                DestinationAccountId = "01232091828",
                DestinationBankCode = "002Bank",
                Amount = 40,
                ClientReference = "thisisatestclientreference",
                Narration = "This is test"
            };

            return selfTransfer;
        }

        public static AuthenticatedTransferRequest intrabankTransfer()
        {
            var intrabankTransfer = new AuthenticatedTransferRequest
            {
                SourceAccountId = "01232091827",
                DestinationAccountId = "01232091828",
                DestinationBankCode = "002Bank",
                Amount = 40,
                ClientReference = "thisisatestclientreference",
                Narration = "This is test",
                Pin = "214365"
            };

            return intrabankTransfer;
        }
    }
}
