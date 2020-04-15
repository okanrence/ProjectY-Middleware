using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class SendOtpDTO
    {
       public string PhoneNumber { get; set; }
       public OtpPurpose OtpPurpose { get; set; }
    }
}
