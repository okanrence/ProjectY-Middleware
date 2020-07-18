using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Session : BaseModel
    {
        public long UserId { get; set; }
        public string AuthToken { get; set; }
        public string DeviceId { get; set; }
    }
}
