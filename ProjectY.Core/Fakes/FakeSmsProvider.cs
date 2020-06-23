using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeSmsProvider : ISmsProvider
    {
        public Task SendSMSAsync(string phoneNumber, string message, string accountNumber = null)
        {
            return Task.CompletedTask;
        }
    }
}
