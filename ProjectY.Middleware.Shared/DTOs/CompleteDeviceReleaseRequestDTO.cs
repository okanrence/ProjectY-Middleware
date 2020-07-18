using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CompleteDeviceReleaseRequestDTO 
    {
        public string DeviceId { get; set; }
        public string ReleaseReference { get; set; }

        public AnswerDTO Answer { get; set; }
        public  bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(ReleaseReference))
            {
                sourceModel = "Release Reference";
                return false;
            }
            if (!Answer.IsValid(out sourceModel))
            {
                return false;
            }
            return true;
        }
    }
}
