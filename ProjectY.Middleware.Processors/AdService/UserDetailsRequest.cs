using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.AdService
{
    public class UserDetailsRequest
    {
        public string RequestId { get; set; }
        public string CountryId { get; set; }
        public string Username { get; set; }
    }
}
