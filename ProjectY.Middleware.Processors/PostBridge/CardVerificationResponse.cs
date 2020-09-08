using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.PostBridge
{

    public class CardVerificationResponse
    {
        public string ResponseMessage { get; set; }
        public string ResponseCode { get; set; }

        public bool IsSuccessful()
        {
            return ResponseCode == "00";
        }
    }
    
    
}
