using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface IMessageProvider
    {
        string GetMessage(string code);
        string GetOtpMessage(OtpPurpose  otpPurpose);
    }
}
