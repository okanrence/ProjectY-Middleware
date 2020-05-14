using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateOnboardingDTO
    {
        public string Bvn { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string PhoneNumber { get; set; }
        public string EmailAddress { get; set; }
        public string DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Title { get; set; }
        public bool IsExistingCustomer { get; set; }
        public string Username { get; set; }
        public string DeviceId { get; set; }
        public string AccountNumber { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;
            if (string.IsNullOrEmpty(Bvn))
            {
                sourceModel = "Bvn";
                return false;
            }

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(Username))
            {
                sourceModel = "Username";
                return false;
            }
            if (string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "Phone number";
                return false;
            }
            if (LastName?.Length > 50 || LastName?.Length < 2)
            {
                sourceModel = "LastName";
                return false;
            }
            if (FirstName?.Length > 50 || FirstName?.Length < 2)
            {
                sourceModel = "FirstName";
                return false;
            }
            if (IsExistingCustomer && string.IsNullOrEmpty(PhoneNumber))
            {
                sourceModel = "AccountNumber";
                return false;
            }
            return true;
        }
    }
}
