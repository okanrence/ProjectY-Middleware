using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcessor
{
    public class BaseResponse
    {

        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }
        public string RequestId { get; set; }

        public bool IsSuccessful()
        {
            return ResponseCode == "00";
        }

    }
}
