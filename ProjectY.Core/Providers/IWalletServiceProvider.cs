using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IWalletServiceProvider
    {
        Task<BasicResponse> CreateWallet(CreateWalletDTO createWalletDTO);
        Task<PayloadResponse<WalletAccountDTO>> GetWallet(string walletNumber);
        Task<PayloadResponse<string>> WalletEnquiry(string walletNumber);
        Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetTransactions(string walletNumber, DateTime start, DateTime end);
        Task<BasicResponse> WalletTransfer(TransferRequestDTO walletTransferRequest);
        Task<BasicResponse> FundWallet(string walletNumber, decimal amount, string narration, string referenceNumber);
        Task<BasicResponse> ReverseTransaction(string reference, string walletNumber);
        Task<BasicResponse> DebitWallet(string walletNumber, decimal amount, string narration, string referenceNumber);
    }
}
