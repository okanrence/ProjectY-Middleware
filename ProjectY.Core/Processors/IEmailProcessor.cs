using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{

    public interface IEmailProcessor
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }

}
