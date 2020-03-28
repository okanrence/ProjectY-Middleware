using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Customer
    {
        public long Id { get; set; }
        public string BVN { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? LastLogin { get; set; }
        public OnboardingStatus OnboardingStatus { get; set; }

    }

    public enum OnboardingStatus
    {
        Started,
        Completed
    }
}
