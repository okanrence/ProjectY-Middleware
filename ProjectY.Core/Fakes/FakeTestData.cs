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
        public static async Task<List<User>> NewUser()
        {
            var newUsers = new List<User>();

            var _cryptoProvider = new CryptoProvider();

            var passwordSalt = await _cryptoProvider.GenerateSaltAsync();
            var password = await _cryptoProvider.GenerateHashAsync("Maintester1@123", passwordSalt);

            var pinSalt = await _cryptoProvider.GenerateSaltAsync();
            var pin = await _cryptoProvider.GenerateHashAsync("214365", pinSalt);

            var newUser1 = new User
            {
                Bvn = "22200000001",
                AccountNumber = "01232091827",
                Username = "Maintester1",
                FirstName = "John",
                MiddleName = "A.",
                LastName = "Doe1",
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
                ProfileStatus = ProfileStatus.Active,
                OnboardingStatus = OnboardingStatus.Completed
            };

            var newUser2 = new User
            {
                Bvn = "22200000002",
                AccountNumber = "01232091827",
                Username = "Maintester2",
                FirstName = "John",
                MiddleName = "A.",
                LastName = "Doe2",
                EmailAddress = "john2@doe.com",
                DateOfBirth = Convert.ToDateTime("01-May-1956"),
                PhoneNumber = "08000000002",
                Gender = "Male",
                Title = "Mr",
                DateCreated = DateTime.Now,
                Password = password,
                PasswordSalt = passwordSalt,
                FailedLoginCount = 0,
                ProfileStatus = ProfileStatus.Disabled,
                OnboardingStatus = OnboardingStatus.Completed
            };

            var newUser3 = new User
            {
                Bvn = "22200000003",
                AccountNumber = "01232091827",
                Username = "Maintester3",
                FirstName = "John",
                MiddleName = "A.",
                LastName = "Doe3",
                EmailAddress = "john3@doe.com",
                DateOfBirth = Convert.ToDateTime("01-May-1956"),
                PhoneNumber = "08000000003",
                Gender = "Male",
                Title = "Mr",
                DateCreated = DateTime.Now,
                Password = password,
                PasswordSalt = passwordSalt,
                Pin = pin,
                PinSalt = pinSalt,
                FailedLoginCount = 0,
                ProfileStatus = ProfileStatus.Locked,
                OnboardingStatus = OnboardingStatus.Completed
            };

            newUsers.Add(newUser1);
            newUsers.Add(newUser2);
            newUsers.Add(newUser3);

            return newUsers;
    }

        public static async Task<SecretQuestion[]> NewSecreteQuestions()
        {
            var _cryptoProvider = new CryptoProvider();
            var secreQuestions = new SecretQuestion[2];

            var salt1 = await _cryptoProvider.GenerateSaltAsync();
            var hashedAnswer1 = await _cryptoProvider.GenerateHashAsync("John".ToLower(), salt1);
            secreQuestions[0] = new SecretQuestion
            {
                Question = "my name",
                Answer = hashedAnswer1,
                AnswerSalt = salt1,
                UserId = 1,
                DateCreated = DateTime.Now,
                QuestionReference = Guid.NewGuid().ToString()
            };

            var salt2 = await _cryptoProvider.GenerateSaltAsync();
            var hashedAnswer2 = await _cryptoProvider.GenerateHashAsync("Team Leader".ToLower(), salt2);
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

        public static Device NewDevice()
        {
            var device = new Device
            {
                DateCreated = DateTime.UtcNow,
                DeviceId = "ABCD123456",
                IsActive = true,
                UserId = 1,
                Model = "Nokia"
            };

            return device;
        }
    }
}
