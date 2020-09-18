using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class ScheduledPayment : BaseModel
    {
        public long UserId { get; set; }
        public string Reference { get; set; }
        public string PaymentDetails { get; set; }
        public DateTime StartDate { get; set; }
        public int MaxIterations { get; set; }
        public int CurrentIteration { get; set; }
        public ScheduleType ScheduleType { get; set; }
        public ScheduleFrequency ScheduleFrequency { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateLastUpdated { get; set; }
        public string CheckSum { get; set; }
        public string CheckSumSalt { get; set; }

    }

    public enum ScheduleType
    {
        Transfer= 1,
        BillPayment,
        Airtime
    }

    public enum ScheduleFrequency
    {
        OneOff = 1,
        Weekly,
        Monthly
    }


}
