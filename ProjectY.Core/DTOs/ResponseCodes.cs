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
        public const string INVALID_INPUT_PARAMETER = "003";
        public const string CUSTOMER_NOT_FOUND = "004";
        public const string CUSTOMER_ALREADY_EXIST = "005";
        public const string SERVER_ERROR = "006";
        public const string CUSTOMER_CREATION_FAILED = "007";
        public const string INVALID_BVN = "008";


    }
}
