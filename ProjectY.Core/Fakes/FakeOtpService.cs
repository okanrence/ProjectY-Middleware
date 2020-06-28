using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeOtpService : IOtpProcessor
    {
        private readonly ILogger _logger;

        public FakeOtpService(ILogger<FakeOtpService> logger)
        {
            _logger = logger;
        }

        public Task<BasicResponse> SendOtpAsync(string phoneNumber, OtpPurpose otpPurpose)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public Task<BasicResponse> ValidateOtpAsync(string phoneNumber, string otp, OtpPurpose otpPurpose)
        {
            var result = new BasicResponse(false);

            if (!otp.Equals("123456"))
            {
                result.FaultType = FaultMode.INVALID_OBJECT_STATE;
                result.Error = new ErrorResponse() { ErrorCode = ResponseCodes.INVALID_OTP, Description = "Invalid OTP" };
                return Task.FromResult(result);
            }

            result.IsSuccessful = true;
            return Task.FromResult(result);

        }
    }
}