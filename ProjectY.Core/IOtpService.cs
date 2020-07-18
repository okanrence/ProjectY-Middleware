using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IOtpService
    {
        Task<BasicResponse> SendOtpAsync(string phoneNumber, OtpPurpose otpPurpose);
        Task<BasicResponse> ValidateOtpAsync(string phoneNumber, string otp, OtpPurpose otpPurpose);
    }
}
