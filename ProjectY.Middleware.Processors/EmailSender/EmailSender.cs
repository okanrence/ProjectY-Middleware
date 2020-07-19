using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using System;
using System.IO;
using System.Threading.Tasks;
using static ProjectY.Middleware.Shared.ApplicationConstants;

namespace ProjectY.Middleware.Processors.EmailSender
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

            var htmlTemplate = await _cacheProvider.Get<string>(CacheKeys.EMAIL_TEMPLATE);

            if (string.IsNullOrEmpty(htmlTemplate))
            {
                htmlTemplate = await File.ReadAllTextAsync(_emailSettings.TemplatePath);

                if (string.IsNullOrEmpty(htmlTemplate))
                {
                    _logger.LogCritical("Could not find email template");
                    return;
                }
                await _cacheProvider.Set(CacheKeys.EMAIL_TEMPLATE, htmlTemplate);

            }


            htmlTemplate = htmlTemplate.Replace("{messageBody}", body);

            var builder = new BodyBuilder { HtmlBody = htmlTemplate };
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
