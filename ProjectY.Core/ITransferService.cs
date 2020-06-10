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
        Task<BasicResponse> SelfTransfer(TransferRequest request, long userId);
        Task<BasicResponse> BeneficiaryTransfer(BeneficiaryTransferRequestDTO request, long userId);
        Task<PayloadResponse<AccountResponseDTO>> GetAccountName(string accountNumber, string bankCode);

    }
}
