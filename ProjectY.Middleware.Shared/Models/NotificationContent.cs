using ProjectY.Middleware.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Shared.Models
{
    public class NotificationContent
    {
        public long Id { get; set; }
        public NotificationMode NotificationMode { get; set; }
        public string NotificationSubject { get; set; }
        public string MessageBody { get; set; }
        public NotificationType NotificationType { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public string TemplateName { get; set; }
    }
}
