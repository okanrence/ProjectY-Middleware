using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.BillPayments
{

    [Serializable()]
   public class BaseResponse
    {
        public bool IsSuccessful()
        {
            return ResponseCode == "90000";
        }
        public string ResponseCode { get; set; }
    }
}
