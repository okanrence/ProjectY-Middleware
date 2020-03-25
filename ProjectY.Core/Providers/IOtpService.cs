using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IOtpService
    {
        Task<string> CreateOtpMessage(string username, OtpPurpose otpPurpose);
        Task<BasicResponse> ValidateOtp(string username, string otp, OtpPurpose otpPurpose);
    }
}
