using ProjectY.Middleware.Processors.BankBranchServices;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
    public interface IBankBranchProcessor
    {
        Task<PayloadResponse<IEnumerable<StateDTO>>> GetStates();
        Task<PayloadResponse<IEnumerable<BranchDTO>>> GetBranchesByState(string stateCode);
    }
}
