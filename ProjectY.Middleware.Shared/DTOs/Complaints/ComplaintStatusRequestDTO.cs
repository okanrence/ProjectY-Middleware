using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ComplaintStatusRequestDTO
    {
        public string TrackingNumber { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;
            if (string.IsNullOrEmpty(TrackingNumber))
            {
                sourceModel = "Tracking Number";
                return false;
            }
            return true;
        }
    }
}
