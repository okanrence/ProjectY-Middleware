using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ValidateOtpDTO
    {
       public string PhoneNumber { get; set; }
       public string Otp { get; set; }
       public OtpPurpose OtpPurpose { get; set; }
    }
}
