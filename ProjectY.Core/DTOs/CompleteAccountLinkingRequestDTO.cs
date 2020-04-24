using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class CompleteAccountLinkingRequestDTO
    {
        public string OTP { get; set; }
        public string Reference { get; set; }
        public bool IsValid(out string sourceModel)
        {
            sourceModel = string.Empty;
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP";
                return false;
            }
            if (string.IsNullOrEmpty(Reference))
            {
                sourceModel = "Reference";
                return false;
            }

            return true;
        }
    }
}
