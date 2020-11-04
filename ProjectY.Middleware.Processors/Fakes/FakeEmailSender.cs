using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeEmailSender : IEmailProcessor
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage, string templatename)
        {
            return Task.CompletedTask; 
        }
    }
}
