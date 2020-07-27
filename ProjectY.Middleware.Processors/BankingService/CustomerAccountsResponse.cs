using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class CustomerAccountsResponse : BaseResponse
    {
        public IEnumerable<AccountInformation> Accounts { get; set; }
    }

   
}
