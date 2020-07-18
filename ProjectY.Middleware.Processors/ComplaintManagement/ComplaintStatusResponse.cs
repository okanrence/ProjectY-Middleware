using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.ComplaintManagement
{
    public class ComplaintStatusResponse : BaseResponse
    {
        public bool IsSuccess { get; set; }
        public string Status { get; set; }
        public string StatusReason { get; set; }
    }
}
