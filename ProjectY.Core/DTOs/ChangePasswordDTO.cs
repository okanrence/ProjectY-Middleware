using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ChangePasswordDTO
    {
        public string OldPassword { get; set; }
        public NewPasswordDTO NewPassword { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;

            if (string.IsNullOrEmpty(OldPassword))
            {
                sourceModel = "Old Password";
                return false;
            }
            if (!NewPassword.IsValid(out sourceModel))
            {
                return false;
            }
            return true;
        }
    }
}
