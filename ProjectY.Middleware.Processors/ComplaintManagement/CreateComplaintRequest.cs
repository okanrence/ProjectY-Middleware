using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.ComplaintManagement
{
    public class CreateComplaintRequest : CreateComplaintBaseRequest
    {
        public string CountryId { get; set; }
        public string ComplaintOrigin { get; set; }
        public string CustomerCIF { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string Title { get; set; }
        public string MobileNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string Priority { get; set; }
        public string SourceChannel { get; set; }
    }
}
