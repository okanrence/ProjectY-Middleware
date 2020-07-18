using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Job
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Data { get; set; }
        public JobFrequency Frequency { get; set; }
        public JobType Type { get; set; }
        public JobStatus Status { get; set; }
        public JobLastKnownStatus LastKnownStatus { get; set; }
        public string LastKnownStatusMessage { get; set; }
        public int PreferredDayOfTheWeek { get; set; }
        public int PreferredDayOfTheMonth { get; set; }
        public DateTime? PreferredExecutionDate { get; set; }
        public string CheckSum { get; set; }
        public string CheckSumSalt { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

    public enum JobFrequency
    {
        OneOf =1, Weekly, Monthly
    }
    public enum JobType
    {
        Transfer = 1, BillsPayment
    }
    public enum JobStatus
    {
        Active = 1, Completed
    }
    public enum JobLastKnownStatus
    {
        Active =1, Successful, Failed
    }
}
