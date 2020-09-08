using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IBankUtilityService
    {
        Task<PayloadResponse<IEnumerable<StateDTO>>> GetStatesAsync();
        Task<PayloadResponse<IEnumerable<BranchDTO>>> GetBranchesAsync(string stateCode);
    }
}
