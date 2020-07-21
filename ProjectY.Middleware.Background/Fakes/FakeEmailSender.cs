using NETCore.MailKit.Core;
using ProjectY.Middleware.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Bankground.Fakes
{
    public class FakeEmailSender : IEmailProcessor
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return Task.CompletedTask; 
        }
    }
}
