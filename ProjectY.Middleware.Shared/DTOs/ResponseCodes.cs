using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class ResponseCodes
    {
        public const string INVALID_OTP = "E001";
        public const string EXPIRED_OTP = "E002";
        public const string INVALID_INPUT_PARAMETER = "E003";
        public const string USER_ALREADY_EXIST = "E004";
        public const string INVALID_BVN = "E005";
        public const string NO_PHONE_NUMBER_FOUND= "E006";
        public const string INVALID_PASSWORD_FORMAT = "E007";
        public const string INVALID_PIN_FORMAT = "E008";
        public const string INVALID_LOGIN_DETAILS = "E009";
        public const string INVALID_SESSION_TOKEN = "E010";
        public const string INVALID_DOB = "E011";
        public const string OLD_PIN_MATCH = "E012";
        public const string INVALID_OLD_PIN = "E013";
        public const string INVALID_OLD_PASSWORD = "E014";
        public const string OLD_PASSWORD_MATCH = "E015";
        public const string ACCOUNT_LOCKED = "E016";
        public const string ACCOUNT_DISABLED = "E017";
        public const string NEW_DEVICE_DETECTED = "E018";
        public const string DEVICE_LIMIT_REACHED = "E019";
        public const string DEVICE_MISMATCH = "E020";
        public const string DEVICE_DISABLED = "E021";
        public const string DEVICE_NOT_AVAILABLE = "E022";
        public const string INCORRECT_ANSWER = "E023";
        public const string NO_CARDS_FOUND = "E024";
        public const string POSTILLON_ERROR = "E025";
        public const string CARD_MISMATCH = "E026";
        public const string ACCOUNT_NOT_FOUND = "E027";
        public const string ACCOUNT_NOT_ALLOWED = "E028";
        public const string REQUEST_NOT_FOUND = "E029";
        public const string INVALID_REQUEST_STATE = "E030";
        public const string USER_NOT_FOUND = "E031";
        public const string REQUEST_MISMATCH = "E032";
        public const string INCORRECT_TRANSACTION_PIN = "E033";
        public const string USERNAME_ALREADY_TAKEN = "E034";
        public const string PHONE_ALREADY_USED = "E035";
        public const string NO_QUESTIONS = "E036";
        public const string BVN_ALREADY_REGISTERED = "E037";
        public const string ACCOUNT_MISMATCH = "E038";
        public const string BENEFICIARY_NOT_FOUND = "E039";
        public const string COMPLAINT_NOT_FOUND = "E040";
        public const string ACCOUNT_CUSTOMER_MISMATCH = "E041";
        public const string NO_EMAIL = "E042";
        public const string NO_PIN = "E043";
        public const string USER_DEVICE_ALREADY = "E044";
        public const string CANNOT_REMOVE_LOGGED_IN_DEVICE = "E045";
        public const string DEVICE_NOT_FOUND = "E046";
        public const string RELEASE_DEVICE_NOT_STARTED = "E047";
        public const string CARD_REQUEST_ERROR = "E048";



        public const string GENERAL_ERROR = "E999";


    }
}
