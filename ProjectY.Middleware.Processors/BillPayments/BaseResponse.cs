using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectY.Middleware.Processors.BillPayments
{

    [Serializable()]
   public class BaseResponse
    {
        public bool IsSuccessful()
        {
            return new string[] { "90000", "90009" }.Contains( ResponseCode);
        }
        public string ResponseCode { get; set; }
    }
}
