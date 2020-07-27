using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class NameEnquiryResponse : BaseResponse
    {
        public string AccountName { get; set; }
    }
}
