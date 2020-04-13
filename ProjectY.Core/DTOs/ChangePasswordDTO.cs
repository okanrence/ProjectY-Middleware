using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ChangePasswordDTO
    {
        public string OldPassword { get; set; }
        public PasswordDTO ChangePassword { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(OldPassword))
            {
                sourceModel = "Old Password";
                return false;
            }
            if (string.IsNullOrEmpty(ChangePassword.Password) || !(ChangePassword.Password.Equals(ChangePassword.ConfirmPassword)))
            {
                sourceModel = "New Password";
                return false;
            }
            return true;
        }
    }
}
