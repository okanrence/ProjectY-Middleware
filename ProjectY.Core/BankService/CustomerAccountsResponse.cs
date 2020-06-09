using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.BankService
{
    public class CustomerAccountsResponse : BaseResponse
    {
        public IEnumerable<AccountInformation> Accounts { get; set; }
    }

   
}
