using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Models
{
    public class ReleasedDevice
    {
        public long Id { get; set; }
        public string DeviceId { get; set; }
        public string Model { get; set; }
        public long? UserId { get; set; }
        public string ReleaseReference { get; set; }
        public string ReleaseStatus { get; set; }
        public DateTime? DateCreated { get; set; }
        public DateTime DateReleased { get; set; }
    }

    public enum ReleaseStatus 
    { 
        Started = 1,
        Completed
    }
}
