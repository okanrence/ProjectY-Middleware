using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateSecretQuestionResetRequestDTO : BaseCardDTO
    {
        public string DeviceId { get; set; }

        public new bool IsValid(out string sourceModel)
        {
            
            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }

            return base.IsValid(out sourceModel);
        }
    }
}
