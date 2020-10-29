using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ValidateBvnDTO
    {
        public string Bvn { get; set; }
        public string DateOfBirth { get; set; }


        public bool IsValid(out string problemSource)
        {
            problemSource = string.Empty;

            if (string.IsNullOrEmpty(Bvn))
            {
                problemSource = "Username";
                return false;
            }
            if (string.IsNullOrEmpty(DateOfBirth))
            {
                problemSource = "Device Id";
                return false;
            }

            return true;
        }
    }
}
