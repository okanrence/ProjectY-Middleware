using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.DTOs
{
    public class CompleteSecretQuestionResetRequestDTO
    {
        public string DeviceId { get; set; }
        public string Username { get; set; }
        public SecretQuestionDTO[] SecretQuestions { get; set; }
        public string OTP { get; set; }

        public bool IsValid(out string sourceModel)
        {
            if (string.IsNullOrEmpty(DeviceId))
            {
                sourceModel = "Device Id";
                return false;
            }
            if (string.IsNullOrEmpty(OTP))
            {
                sourceModel = "OTP";
                return false;
            }
            sourceModel = string.Empty;
            if (SecretQuestions == null || SecretQuestions.Length != 2)
            {
                sourceModel = "Secret Question";
                return false;
            }

            foreach (var question in SecretQuestions)
            {
                if (!question.IsValid(out sourceModel))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
