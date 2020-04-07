using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ChangePasswordDTO
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmNewPassword { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(OldPassword))
            {
                sourceModel = "Old Password";
                return false;
            }
            if (string.IsNullOrEmpty(NewPassword) || !(NewPassword.Equals(ConfirmNewPassword)))
            {
                sourceModel = "New Password";
                return false;
            }
            return true;
        }
    }
}
