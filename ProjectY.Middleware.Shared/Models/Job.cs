using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Job : BaseModel
    {
        public long UserId { get; set; }
        public string Data { get; set; }
        public JobFrequency Frequency { get; set; }
        public JobType JobType { get; set; }
        public JobStatus Status { get; set; }
        public string ErrorMessage { get; set; }
        public DayOfWeek PreferredDayOfTheWeek { get; set; }
        public int PreferredDayOfTheMonth { get; set; }
        public DateTime? PreferredExecutionDate { get; set; }
        public string CheckSum { get; set; }
        public string CheckSumSalt { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

    public enum JobFrequency
    {
        OneOff = 1,
        Weekly, 
        Monthly
    }
    public enum JobType
    {
        MultipleTransfer = 1, 
        ScheduledTransfer, 
        BillsPayment
    }
    public enum JobStatus
    {
        Active = 1, 
        InProcess,
        Completed
    }
   
}
