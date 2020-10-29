using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class AirtimeRequest
    {
        public decimal Amount { get; set; }
        public string PaymentCode { get; set; }
        public string ClientReference { get; set; }
        public string SourceAccountNumber { get; set; }
        public string CustomerId { get; set; }
        public string CustomerMobile { get; set; }
        public string CustomerEmail { get; set; }
        public bool IsScheduled { get; set; }
        public ScheduleBaseDTO ScheduleInformation { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(SourceAccountNumber))
            {
                problemSource = "Source account number";
                return false;
            }
           
            if (Amount <= 0)
            {
                problemSource = "Amount";
            }
           
            if (string.IsNullOrEmpty(ClientReference))
            {
                problemSource = "Client Reference";
            }
            if (string.IsNullOrEmpty(PaymentCode))
            {
                problemSource = "Payment Code";
                return false;
            }


            if (IsScheduled && !ScheduleInformation.IsValid(out problemSource))
            {
                return false;
            }

            return true;
        }
    }
}
