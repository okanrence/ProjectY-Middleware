using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ScheduledPaymentsDTO
    {
        public long UserId { get; set; }
        public string Reference { get; set; }
        public BaseTransferRequestDTO PaymentDetails { get; set; }
        public DateTime StartDate { get; set; }
        public int MaxIterations { get; set; }
        public int CurrentIteration { get; set; }
        public string ScheduleType { get; set; }
        public string ScheduleFrequency { get; set; }
        public DateTime DateCreated { get; set; }
    }
}
