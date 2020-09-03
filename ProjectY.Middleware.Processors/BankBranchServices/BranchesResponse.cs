using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Processors.BankBranchServices
{
    public class BranchesResponse : BaseResponse
    {
        public IEnumerable<StateAndBranchBaseDTO> Branches { get; set; }
    }
}
