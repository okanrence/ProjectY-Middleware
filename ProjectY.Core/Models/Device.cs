using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class Device
    {
        public long Id { get; set; }
        public string DeviceId { get; set; }
        public bool IsActive { get; set; }
        public string Model { get; set; }
        public User User { get; set; }
        public long? UserId { get; set; }
        public DateTime? DateCreated { get; set; }
    }
}
