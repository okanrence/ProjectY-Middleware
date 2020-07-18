using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.ComplaintManagement
{
    public class ComplaintManagementServiceSettings
    {
        public string BaseAddress { get; set; }
        public string CreateComplaintEndPoint { get; set; }
        public string ComplaintStatusEndPoint { get; set; }
        public string Token { get; set; }
        public string ComplaintOrigin { get; set; }
        public string CountryId { get; set; }
    }
}
