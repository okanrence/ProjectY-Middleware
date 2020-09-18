using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class DateRangeDTO
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;
            if (!DateTime.TryParse(StartDate, out var dtStartDate))
            {
                problemSource = "Start Date";
                return false;
            }
            if (!DateTime.TryParse(EndDate, out var dtEndDate))
            {
                problemSource = "End Date";
                return false;
            }
            if (dtStartDate > DateTime.Now.Date)
            {
                problemSource = "Future Start date supplied";
                return false;
            }
            if (dtEndDate < dtStartDate)
            {
                problemSource = "End Date is less than start date";
                return false;
            }
            return true;
        }
    }
}
