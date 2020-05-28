using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public static class FakeTestData
    {
        public static async Task<User> NewUser()
        {
            var _cryptoProvider = new CryptoProvider();

            var passwordSalt = await _cryptoProvider.GenerateSalt();
            var password = await _cryptoProvider.GenerateHash("Tester@123", passwordSalt);

            var pinSalt = await _cryptoProvider.GenerateSalt();
            var pin = await _cryptoProvider.GenerateHash("214365", pinSalt);

            var newUser = new User
            {
                Bvn = "22200000001",
                AccountNumber = "01232091827",
                Username = "Tester1".ToLower(),
                FirstName = "John",
                MiddleName = "Doe1",
                LastName = "A.",
                EmailAddress = "john1@doe.com",
                DateOfBirth = Convert.ToDateTime("01-May-1956"),
                PhoneNumber = "08000000001",
                Gender = "Male",
                Title = "Mr",
                DateCreated = DateTime.Now,
                Password = password,
                PasswordSalt = passwordSalt,
                Pin = pin,
                PinSalt = pinSalt,
                FailedLoginCount = 0,
                ProfileStatus = ProfileStatus.Inactive,
                OnboardingStatus = OnboardingStatus.Started
            };

            return newUser;
        }

        public static async Task<SecretQuestion[]> NewSecreteQuestions()
        {
            var _cryptoProvider = new CryptoProvider();
            var secreQuestions = new SecretQuestion[2];

            var salt1 = await _cryptoProvider.GenerateSalt();
            var hashedAnswer1 = await _cryptoProvider.GenerateHash("John", salt1);
            secreQuestions[0] = new SecretQuestion
            {
                Question = "my name",
                Answer = hashedAnswer1,
                AnswerSalt = salt1,
                UserId = 1,
                DateCreated = DateTime.Now,
                QuestionReference = Guid.NewGuid().ToString()
            };

            var salt2 = await _cryptoProvider.GenerateSalt();
            var hashedAnswer2 = await _cryptoProvider.GenerateHash("Team Leader", salt2);
            secreQuestions[1] = new SecretQuestion
            {
                Question = "my position",
                Answer = hashedAnswer2,
                AnswerSalt = salt2,
                UserId = 1,
                DateCreated = DateTime.Now,
                QuestionReference = Guid.NewGuid().ToString()
            };

            return secreQuestions;

        }
    }
}
