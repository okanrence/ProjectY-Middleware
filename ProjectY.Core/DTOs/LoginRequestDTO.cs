using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class LoginRequestDTO
    {
        public string DeviceId { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
    }
}
