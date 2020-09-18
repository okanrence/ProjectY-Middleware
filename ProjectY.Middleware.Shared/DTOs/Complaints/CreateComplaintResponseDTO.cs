using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CreateComplaintResponseDTO : ComplaintStatusResponseDTO
    {
        public string TrackingNumber { get; set; }
    }
}
