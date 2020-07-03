using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class DeviceReleaseRequestDTO : AnswerDTO
    {
        public string DeviceId { get; set; }

        public new bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            return base.IsValid(out sourceModel);
        }
    }
}
