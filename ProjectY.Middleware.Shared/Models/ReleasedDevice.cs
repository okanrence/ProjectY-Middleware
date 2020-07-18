using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class ReleasedDevice : BaseModel
    {
        public string DeviceId { get; set; }
        public string Model { get; set; }
        public long? UserId { get; set; }
        public string ReleaseReference { get; set; }
        public string ReleaseStatus { get; set; }
        public DateTime DateReleased { get; set; }
    }

    public enum ReleaseStatus 
    { 
        Started = 1,
        Completed
    }
}
