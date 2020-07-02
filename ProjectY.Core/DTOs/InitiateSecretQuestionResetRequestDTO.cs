using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class InitiateSecretQuestionResetRequestDTO : CardValidationDTO
    {
        public string UserName { get; set; }
        public string DeviceId { get; set; }

        public new bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(UserName))
            {
                problemSource = "User Name";
                return false;
            }
            if (string.IsNullOrEmpty(DeviceId))
            {
                problemSource = "Device Id";
                return false;
            }
            return base.IsValid(out problemSource);
        }
    }
}
