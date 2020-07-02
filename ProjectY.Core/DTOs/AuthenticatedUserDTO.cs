using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class AuthenticatedUserDTO
    {
        public long UserId { get; set; }
        public string DeviceId { get; set; }
    }
}
