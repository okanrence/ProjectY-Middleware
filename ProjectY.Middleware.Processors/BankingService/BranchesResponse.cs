using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    public class BranchesResponse : BaseResponse
    {
        public IEnumerable<BranchDetailsResponse> Branches { get; set; }
    }
}
