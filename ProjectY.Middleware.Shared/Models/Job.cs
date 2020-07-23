using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class Job : BaseModel
    {
        public long UserId { get; set; }
        public long ScheduleId { get; set; }
        public string JobData { get; set; }
        public virtual ScheduledPayment scheduledPayment { get; set; }
        public JobType JobType { get; set; }
        public JobStatus Status { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? NextExecutionDate { get; set; }
        public DateTime? DateUpdated { get; set; }
    }

    public enum JobType
    {
        ScheduledTransfer=1, 
        BillsPayment
    }
    public enum JobStatus
    {
        Active = 1, 
        InProcess,
        Completed
    }
   
}
