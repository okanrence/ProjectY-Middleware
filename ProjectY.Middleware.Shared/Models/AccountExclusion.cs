using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class AccountExclusion : BaseModel
    {
        public long UserId { get; set; }
        public string AccountNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime? DateUpdated { get; set; }
    }
}
