using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ITransferService
    {
        Task<PayloadResponse<IEnumerable<OtherBankDTO>>> GetBanks();
        Task<BasicResponse> Transfer(AuthenticatedTransferRequest request, long userId);
        Task<BasicResponse> SelfTransfer(TransferRequestDTO request, long userId);
        Task<PayloadResponse<NameEnquiryResponseDTO>> GetAccountName(string accountNumber, string bankCode);
        Task<BasicResponse> BeneficiaryTransfer(BeneficiaryTransferRequestDTO request, long userId);

    }
}
