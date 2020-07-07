using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ITransferService
    {
        Task<PayloadResponse<IEnumerable<OtherBankDTO>>> GetBanksAsync();
        Task<BasicResponse> TransferAsync(AuthenticatedTransferRequest request, long userId);
        Task<BasicResponse> SelfTransferAsync(TransferRequestDTO request, long userId);
        Task<PayloadResponse<MultipleTransferResponseDTO>> MultipleTransferAsync(MultipleTransferRequestDTO request, long userId);
        Task<PayloadResponse<NameEnquiryResponseDTO>> GetAccountNameAsync(string accountNumber, string bankCode);
        Task<BasicResponse> BeneficiaryTransferAsync(BeneficiaryTransferRequestDTO request, long userId);

    }
}
