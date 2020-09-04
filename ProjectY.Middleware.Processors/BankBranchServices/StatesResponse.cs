using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankBranchServices
{
    public class StatesResponse : BaseResponse
    {
        public IEnumerable<StateDetailsResponse> States { get; set; }
    }
}
