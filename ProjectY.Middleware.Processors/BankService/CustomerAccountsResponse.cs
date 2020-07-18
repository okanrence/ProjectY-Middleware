using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankService
{
    public class CustomerAccountsResponse : BaseResponse
    {
        public IEnumerable<AccountInformation> Accounts { get; set; }
    }

   
}
