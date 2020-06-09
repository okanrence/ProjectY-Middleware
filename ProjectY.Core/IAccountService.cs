using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IAccountService
    {
        Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetUserAccounts(long userId);
        Task<BasicResponse> AddExclusion(AccountExclusionRequestDTO request, long userId);
        Task<BasicResponse> RemoveExclusion(AccountExclusionRequestDTO request, long userId);
    }
}
