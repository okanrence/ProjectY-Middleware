using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class LogoutRequestDTO
    {
        public string PhoneNumber { get; set; }
        public string SessionToken { get; set; }
    }
}
