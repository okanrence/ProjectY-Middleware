using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.ComplaintManagement
{
    public class BaseResponse
    {
        public string ResponseCode { get; set; }
        public string ResponseDescription { get; set; }

        public bool IsSuccessful()
        {
            return ResponseCode == "00";
        }
    }
}
