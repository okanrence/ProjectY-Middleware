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
        public const string INVALID_BVN = "006";
        public const string INVALID_PHONE_NUMBER = "007";
        public const string INVALID_PASSWORD_FORMAT = "008";
        public const string INVALID_PIN_FORMAT = "009";
        public const string INVALID_LOGIN_DETAILS = "010";
        public const string INVALID_SESSION_TOKEN = "011";
        public const string GENERAL_ERROR = "012";
        public const string INVALID_DOB_RANGE = "013";
        public const string NO_PIN = "014";
        public const string OLD_PIN_MATCH = "015";
        public const string INVALID_OLD_PIN = "016";
        public const string INVALID_OLD_PASSWORD = "017";
        public const string OLD_PASSWORD_MATCH = "018";
        public const string ACCOUNT_LOCKED = "019";
        public const string ACCOUNT_DISABLED = "020";
        public const string NEW_DEVICE_DETECTED = "021";
        public const string DEVICE_LIMIT_REACHED = "022";
        public const string DEVICE_MISMATCH = "023";
        public const string DEVICE_DISABLED = "024";
        public const string DEVICE_NOT_AVAILABLE = "025";
        public const string INCORRECT_ANSWER = "026";
        public const string NO_CARDS_FOUND = "027";
        public const string POSTILLON_ERROR = "028";
        public const string NO_MATCHING_CARDS_FOUND = "029";
        public const string ACCOUNT_NOT_FOUND = "030";
        public const string ACCOUNT_NOT_ALLOWED = "031";
        public const string REQUEST_NOT_FOUND = "032";
        public const string ACCOUNT_ALREADY_LINKED = "033";
        public const string NO_LINKED_ACCOUNT = "034";
        public const string INCORRECT_TRANSACTION_PIN = "035";
        public const string INSUFFICIENT_FUND = "036";

    }
}
