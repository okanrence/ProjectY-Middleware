using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Device : BaseModel
    {
        public string DeviceId { get; set; }
        public string Model { get; set; }
        public User User { get; set; }
        public long? UserId { get; set; }
    }
}
