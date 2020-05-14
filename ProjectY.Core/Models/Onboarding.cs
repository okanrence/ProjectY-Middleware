using System;

namespace ProjectY.Middleware.Core.Models
{
    public class Onboarding
    {
        public long Id { get; set; }
        public string DeviceId { get; set; }
        public string Reference { get; set; }
        public string Bvn { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string EmailAddress { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsExistingCustomer { get; set; }
        public DateTime DateCreated { get; set; }
        public OnboardingStatus OnboardingStatus { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public string AccountNumber { get; set; }
        public Onboarding()
        {
            DateCreated = DateTime.Now;
        }
    }

    public enum OnboardingStatus
    {
        Started = 1,
        AccountCreated,
        Completed
    }
}
