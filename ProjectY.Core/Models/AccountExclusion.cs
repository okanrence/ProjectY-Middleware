using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class AccountExclusion
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string AccountNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }
    }
}
