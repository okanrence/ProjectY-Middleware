using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class User : BaseModel
    {

        public const int MAX_LOGIN_COUNT = 3;

        public string Bvn { get; set; }
        public string AccountNumber { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public DateTime? LastLogin { get; set; }
        public string Password { get; set; }
        public string PasswordSalt { get; set; }
        public string Pin { get; set; }
        public string PinSalt { get; set; }
        public string Cif { get; set; }
        public int FailedLoginCount { get; set; }
        public bool IsLocked { get { return FailedLoginCount >= MAX_LOGIN_COUNT; } }

        public ProfileStatus ProfileStatus { get; set; }
        public OnboardingStatus OnboardingStatus { get; set; }

        public void ResetFailedLoginCount() => FailedLoginCount = 0;
    }



    public enum OnboardingStatus
    {
        Started = 1,
        AccountCreated,
        PhotoAdded,
        Completed
    }

    public enum ProfileStatus
    {
        Inactive,
        Active,
        //  Locked,
        Disabled
    }
}

