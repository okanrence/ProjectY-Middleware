using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Otp
    {
        public long Id { get; set; }
        public string PhoneNumber { get; set; }
        public string Salt { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public OtpPurpose Purpose { get; set; }
    }

    public enum OtpPurpose
    {
        ONBOARDING = 1,
        DEVICE_SWITCH,
        QUESTIONS_RESET,
        PASSWORD_RESET,
        ACCOUNT_LINKING,
        SECRET_QUESTIONS_RESET
    }
}
