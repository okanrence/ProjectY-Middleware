using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
    public interface IBankingServicesProcessor
    {
        Task<PayloadResponse<string>> GetBvn(string accountNumber);
        Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetAccountsAsync(string customerID);
        Task<PayloadResponse<BankAccountDTO>> GetAccountAsync(string accountNumber);
        Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiryAsync(string accountNumber);
        Task<BasicResponse> TransferAsync(LocalTransferDTO request, string reference);
        Task<PayloadResponse<CustomerDetailsDTO>> GetCustomerAsync(string accountNumber);
        Task<BasicResponse> AccountsBelongsToCustomer(string customerID, string sourceAccountNumber);
        Task<BasicResponse> AccountsBelongsToCustomer(string customerID, string sourceAccount, string destinationAccount);
        Task<PayloadResponse<IEnumerable<BranchDetailsResponse>>> GetBranches();

    }
}
