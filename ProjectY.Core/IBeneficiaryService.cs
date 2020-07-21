using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IBeneficiaryService
    {
        Task<BasicResponse> DeactivateAsync(string reference);
        Task<PayloadResponse<IEnumerable<BeneficiariesDTO>>> GetBeneficiariesAsync(long userId);
        Task<BasicResponse> AddBeneficiaryAsync(AddBeneficiaryRequestDTO request, long userId);
    }
}
