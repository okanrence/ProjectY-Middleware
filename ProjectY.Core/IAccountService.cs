using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IAccountService
    {
        Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetUserAccountsAsync(long userId);
        Task<BasicResponse> AddExclusionAsync(AccountExclusionRequestDTO request, long userId);
        Task<BasicResponse> RemoveExclusionAsync(AccountExclusionRequestDTO request, long userId);
    }
}
