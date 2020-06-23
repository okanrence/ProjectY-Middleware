using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.PostBridge;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IFipServiceProvider
    {
        Task<PayloadResponse<NameEnquiryResponseDTO>> NameEnquiryAsync(string accountNumber, string bankCode);
        Task<BasicResponse> TransferAsync(ExternalTransferDTO request);
        Task<IEnumerable<OtherBankDTO>> GetBanksAsync();
    }
}
