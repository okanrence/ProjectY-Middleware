using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared
{
    public interface IMessageProvider
    {
        string GetMessage(string code);
        string GetOtpMessage(OtpPurpose  otpPurpose);
    }
}
