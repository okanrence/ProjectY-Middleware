using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ProjectY.Middleware.Core.DTOs
{
    public class ResponseCodes
    {

        public const string INVALID_OTP = "001";
        public const string EXPIRED_OTP = "002";
        public const string INPUT_VALIDATION_FAILURE = "003";
        public const string CUSTOMER_ALREADY_ONBOARDED = "004";
    }
}
