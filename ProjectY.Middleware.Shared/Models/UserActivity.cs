using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class UserActivity
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Activity { get; set; }
        public string ActivityResult { get; set; }
        public string ResultDescription { get; set; }
        public DateTime ActivityDate { get; set; }
    }

    public enum UserActivityResult
    {
        Successful = 1,
        Failed
    }
}
