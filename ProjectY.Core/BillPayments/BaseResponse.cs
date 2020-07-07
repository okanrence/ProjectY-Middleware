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
            return ResponseCode == 9000;
        }
        public int ResponseCode { get; set; }
    }
}
