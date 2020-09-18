using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class SendOtpDTO
    {
        public OtpPurpose OtpPurpose { get; set; }
        public string PhoneNumber { get; set; }
    }
}
