using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ValidateOtpDTO
    {
       public string PhoneNumber { get; set; }
       public string Otp { get; set; }
       public OtpPurpose OtpPurpose { get; set; }
    }
}
