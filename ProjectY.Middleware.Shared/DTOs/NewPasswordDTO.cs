using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class NewPasswordDTO
    {
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(Password) || !(Password.Equals(ConfirmPassword)))
            {
                problemSource = "New Password";
                return false;
            }
            return true;
        }
    }
}
