using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.StatementProcesor
{
    public class BaseResponse
    {

        public string ResponseCode { get; set; }
        public string ResponseMessage { get; set; }

        public bool IsSuccessful()
        {
            return ResponseCode == "00";
        }

    }
}
