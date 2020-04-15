using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeOtpService : IOtpService
    {
        private readonly ILogger _logger;

        public FakeOtpService(ILogger<FakeNotifier> logger)
        {
            _logger = logger;
        }

        public Task<BasicResponse> SendOtp(string phoneNumber, OtpPurpose otpPurpose)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public Task<BasicResponse> ValidateOtp(string phoneNumber, string otp, OtpPurpose otpPurpose)
        {
            return Task.FromResult(new BasicResponse(true));

        }
    }
}