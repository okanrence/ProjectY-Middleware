using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeNotifier : INotifier
    {
        private readonly ILogger _logger;

        public FakeNotifier(ILogger<FakeNotifier> logger)
        {
            _logger = logger;
        }

        public Task SendEmail(string emailAddress, string message)
        {
            _logger.LogInformation("Sending Email to {0} - {1}", new[] { emailAddress, message });
            return Task.CompletedTask;
        }

        public Task SendSMS(string phoneNumber, string message, string accountNumber)
        {
            _logger.LogInformation("Sending SMS to {0} - {1}", new[] { phoneNumber, message });
            return Task.CompletedTask;
        }

    }
}