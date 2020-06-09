using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IBankServiceProvider
    {
        Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetAccounts(string customerID);
        Task<PayloadResponse<BankAccountDTO>> GetAccount(string accountNumber);
        Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiry(string accountNumber);
        Task<BasicResponse> Transfer(TransferRequestDTO request, string reference);
        Task<PayloadResponse<CustomerDetailsDTO>> GetCustomer(string accountNumber);
    }
}
