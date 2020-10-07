using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ScheduledPaymentRequestDTO : ScheduleBaseDTO
    {
        public BaseTransferRequestDTO TransferDetails { get; set; }
        public bool SaveBeneficiary { get; set; }
        public string Pin { get; set; }
        
        public new bool IsValid(out string problemSource)
        {
            if(!TransferDetails.IsValid(out var source))
            {
                problemSource = source;
                return false;
            }

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }

            return base.IsValid(out problemSource);
        }
    }
}
