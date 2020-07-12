using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.EmailSender
{
    public class EmailSender : IEmailProcessor
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailSender> _logger;
        private readonly ICacheProvider _cacheProvider;

        public EmailSender(IOptions<EmailSettings> emailSettings, ILogger<EmailSender> logger, ICacheProvider cacheProvider)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
            _cacheProvider = cacheProvider;
        }

        public async Task SendEmailAsync(string email, string subject, string body)
        {
            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
            mimeMessage.To.Add(new MailboxAddress(email, email));

            mimeMessage.Subject = subject;

            //async Task<string> func() => await File.ReadAllTextAsync(_emailSettings.TemplatePath);

            var htmlMessage = (await _cacheProvider.GetCached<string>("emailTemplate")) ?? (await File.ReadAllTextAsync(_emailSettings.TemplatePath));

           htmlMessage = htmlMessage.Replace("{messageBody}", body);

            var builder = new BodyBuilder { HtmlBody = htmlMessage };
            mimeMessage.Body = builder.ToMessageBody();

            try
            {
                using var client = new SmtpClient
                {
                    ServerCertificateValidationCallback = (s, c, h, e) => true
                };

                await client.ConnectAsync(_emailSettings.MailServer).ConfigureAwait(false);

                // Note: only needed if the SMTP server requires authentication
               // await client.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.Password).ConfigureAwait(false);
                await client.SendAsync(mimeMessage).ConfigureAwait(false);
                await client.DisconnectAsync(true).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error sending mail to {0}", ex, email);
            }
        }

    }
}
