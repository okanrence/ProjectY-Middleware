using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class BvnSecretQuestionResetRequestDTO : ValidateBvnDTO
    {
        public string Username { get; set; }
        public string DeviceId { get; set; }

        public new bool IsValid(out string problemSource)
        {
            if (string.IsNullOrEmpty(Username))
            {
                problemSource = "Username";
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
