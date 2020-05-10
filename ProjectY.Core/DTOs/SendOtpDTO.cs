using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class SendOtpDTO
    {
        public OtpPurpose OtpPurpose { get; set; }
        public string PhoneNumber { get; set; }
    }
}
