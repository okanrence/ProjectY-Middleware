using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IBankServiceProvider
    {
        Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetAccountsAsync(string customerID);
        Task<PayloadResponse<BankAccountDTO>> GetAccountAsync(string accountNumber);
        Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiryAsync(string accountNumber);
        Task<BasicResponse> TransferAsync(LocalTransferDTO request, long reference);
        Task<PayloadResponse<CustomerDetailsDTO>> GetCustomerAsync(string accountNumber);
    }
}
