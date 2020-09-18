using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CompleteDeviceActivationRequestDTO
    {
        public string UserName { get; set; }
        public string DeviceId { get; set; }
        public string DeviceModel { get; set; }
        public AnswerDTO Answer { get; set; }
        public string OTP { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(UserName))
            {
                sourceModel = "User Name";
                return false;
            }
            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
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

            return true;
        }
    }
}
