using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    class BranchesRequest : BaseRequest
    {
        public BranchesRequest(string countryId) : base(countryId)
        {

        }
    }
}
