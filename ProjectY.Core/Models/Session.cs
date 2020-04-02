using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Session
    {
        public long Id { get; set; }
        public string PhoneNumber { get; set; }
        public string SessionToken { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
