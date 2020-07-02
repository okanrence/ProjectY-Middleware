using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompleteActivateDeviceRequestDTO : BaseActivateDeviceRequestDTO
    {
        public string DeviceModel { get; set; }
        public AnswerDTO Answer { get; set; }
        public string OTP { get; set; }
        public new bool IsValid(out string sourceModel)
        {
            if (string.IsNullOrEmpty(DeviceModel))
            {
                sourceModel = "Device Model";
                return false;
            }
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP";
                return false;
            }
            if (!Answer.IsValid(out sourceModel))
            {
                return false;
            }

            return base.IsValid(out sourceModel);
        }
    }
}
