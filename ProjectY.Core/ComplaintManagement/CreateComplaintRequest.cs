using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.ComplaintManagement
{
    public class CreateComplaintRequest : CreateComplaintBaseRequest
    {
        public string CountryId { get; set; }
        public string ComplaintOrigin { get; set; }
    }
}
