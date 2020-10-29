using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ComplaintDTO
    {
        public string ComplaintType { get; set; }
        public string Category { get; set; }
        public string TrackingNumber { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public decimal TransactionAmount { get; set; }
    }
}
