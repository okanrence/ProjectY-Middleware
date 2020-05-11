using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class User
    {
        public long Id { get; set; }
        public string BVN { get; set; }
        public string Username { get; set; }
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
        public string Password { get; set; }
        public string PasswordSalt { get; set; }
        public string Pin { get; set; }
        public string PinSalt { get; set; }
        public int FailedLoginCount { get; set; }
        public ProfileStatus ProfileStatus { get; set; }

    }

    public enum ProfileStatus
    {
        Active,
        Locked,
        Disabled
    }  
}
