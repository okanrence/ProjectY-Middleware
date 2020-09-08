using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankingService
{
    [Serializable]
    public class BranchDetailsResponse
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public string StateCode { get; set; }
        public string StateName { get; set; }
    }
}
