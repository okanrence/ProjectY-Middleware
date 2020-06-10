using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IBeneficiaryService
    {
        Task<BasicResponse> Deactivate(string reference);
        Task<PayloadResponse<IEnumerable<GetBeneficiariesResponseDTO>>> GetBeneficiaries(long userId);
        Task<BasicResponse> BeneficiaryTransfer(BeneficiaryTransferRequestDTO request, long userId);
    }
}
