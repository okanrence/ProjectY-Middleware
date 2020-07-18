using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Otp : BaseModel
    {
        public string PhoneNumber { get; set; }
        public string Salt { get; set; }
        public string Code { get; set; }
        public bool IsActive { get; set; }
        public OtpPurpose Purpose { get; set; }
    }

    public enum OtpPurpose
    {
        ONBOARDING = 1,
        DEVICE_SWITCH,
        QUESTIONS_RESET,
        PASSWORD_RESET,
        ADD_DEVICE
    }
}
