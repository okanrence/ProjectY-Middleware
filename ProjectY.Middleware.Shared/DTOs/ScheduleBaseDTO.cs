using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ScheduleBaseDTO
    {
        public string PaymentDescription { get; set; }
        public PaymentFrequency PaymentFrequency { get; set; }
        public int? Iterations { get; set; }
        public DateTime? OneTimePaymentDate { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (!Enum.IsDefined(typeof(PaymentFrequency), PaymentFrequency))
            {
                problemSource = "Payment frequency supplied is not defiend";
                return false;
            }
            if (PaymentFrequency.Equals(PaymentFrequency.OneOff))
            {
                if (OneTimePaymentDate == null || OneTimePaymentDate.Value <= DateTime.Now.Date)
                {
                    problemSource = "One-Time Payment Date";
                    return false;
                }
            }

            if (new PaymentFrequency[] { PaymentFrequency.Weekly, PaymentFrequency.Monthly }.Contains(PaymentFrequency))
            {
                if (Iterations == null || Iterations < 1)
                {
                    problemSource = "Number of times";
                    return false;
                }

            }
            return true;
        }
    }

    public enum PaymentFrequency
    {
        OneOff = 1, Weekly, Monthly
    }

}
