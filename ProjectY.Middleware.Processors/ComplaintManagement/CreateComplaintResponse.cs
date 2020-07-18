using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.ComplaintManagement
{
    public class CreateComplaintResponse : BaseResponse
    {
        public bool Status { get; set; }
        public string StatusDescription { get; set; }
        public string TrackingNumber { get; set; }
    }
}
