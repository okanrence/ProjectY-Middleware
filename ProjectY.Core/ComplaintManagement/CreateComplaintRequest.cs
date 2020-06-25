using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.ComplaintManagement
{
    public class CreateComplaintRequest : CreateComplaintBaseRequest
    {
        public string ComplaintOrigin { get; set; }
    }
}
