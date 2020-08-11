using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class AuthenticatedTransfer : BaseTransferRequestDTO
    {
        public bool SaveBeneficiary { get; set; }
        public string Pin { get; set; }
        public bool IsScheduled { get; set; }
        public ScheduleBaseDTO ScheduleInformation { get; set; }
        public new bool IsValid(out string problemSource)
        {

            if (string.IsNullOrEmpty(Pin))
            {
                problemSource = "Pin";
                return false;
            }

            if (IsScheduled && !ScheduleInformation.IsValid(out problemSource))
            {
                return false;
            }


            return base.IsValid(out problemSource);
        }
    }
}
