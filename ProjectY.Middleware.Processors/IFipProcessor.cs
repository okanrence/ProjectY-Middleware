using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
    public interface IFipProcessor
    {
        Task<PayloadResponse<NameEnquiryResponseDTO>> NameEnquiryAsync(string accountNumber, string bankCode);
        Task<PayloadResponse<string>> TransferAsync(ExternalTransferDTO request);
        Task<IEnumerable<OtherBankDTO>> GetBanksAsync();
        Task<PayloadResponse<double>> GetApplicableChargesAsync(double amount);
    }
}
