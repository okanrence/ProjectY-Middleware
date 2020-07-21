using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Bankground.Fakes
{
    public class FakeSmsSender : ISmsProcessor
    {
        public Task SendSMSAsync(string phoneNumber, string message, string accountNumber = null)
        {
            return Task.CompletedTask;
        }
    }
}
