using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.EmailServiceProvider
{
  public  class EmailSettings
    {
        public bool UseSsl { get; set; }
        public string MailServer { get; set; }
        public int MailPort { get; set; }
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public string TemplatePath { get; set; }
       // public string Password { get; set; }
        //public string AdminEmail { get; set; }
    }
}
