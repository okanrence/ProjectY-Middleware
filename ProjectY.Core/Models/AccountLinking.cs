using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class AccountLinking
    {
        public long Id { get; set; }
        public string AccountNumber { get; set; }
        public string AccountPhoneNumber { get; set; }
        public string AccountName { get; set; }
        public long UserId { get; set; }
        public LinkedStatus Status { get; set; }
        public string  Reference { get; set; }
        public string  Checksum { get; set; }
        public string  ChecksumSalt { get; set; }
    }

    public enum LinkedStatus
    {
        Initiated = 1,
        Completed,
        Deactivated
    }
}
