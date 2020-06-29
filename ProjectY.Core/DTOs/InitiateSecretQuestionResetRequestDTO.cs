using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateSecretQuestionResetRequestDTO : BaseCardDTO
    {
        public string DeviceId { get; set; }

        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (!BaseIsValid(out sourceModel)) 
            {
                return false;
            }

            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }

            return true;
        }
    }
}
