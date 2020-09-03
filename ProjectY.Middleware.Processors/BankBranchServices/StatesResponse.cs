using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankBranchServices
{
    public class StatesResponse : BaseResponse
    {
        public IEnumerable<StateAndBranchBaseDTO> States { get; set; }
    }
}
