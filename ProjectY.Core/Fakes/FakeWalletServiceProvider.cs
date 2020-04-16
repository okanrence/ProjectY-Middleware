using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeWalletServiceProvider : IWalletServiceProvider
    {
        public Task<BasicResponse> CreateWallet(CreateWalletDTO createWalletDTO)
        {
            return Task.FromResult(new BasicResponse(true));

        }

        public Task<BasicResponse> DebitWallet(string walletNumber, decimal amount, string narration, string referenceNumber)
        {
            return Task.FromResult(new BasicResponse(true));

        }

        public Task<BasicResponse> FundWallet(string walletNumber, decimal amount, string narration, string referenceNumber)
        {
            return Task.FromResult(new BasicResponse(true));

        }

        public Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetTransactions(string walletNumber, DateTime start, DateTime end)
        {
            var records = new List<StatementRecordDTO>
            {
                new StatementRecordDTO { Amount = 2000, Date = DateTime.Now.AddDays(-1), Description = "wallet pay for internet", IsCredit = false, PostedDate = DateTime.Now.AddDays(-1) },
                new StatementRecordDTO { Amount = 50000, Date = DateTime.Now.AddDays(-2), Description = "transfer from kunle", IsCredit = true, PostedDate = DateTime.Now.AddDays(-2) },
                new StatementRecordDTO { Amount = 200000, Date = DateTime.Now.AddDays(-3), Description = "wallet transfer", IsCredit = true, PostedDate = DateTime.Now.AddDays(-3) },
                new StatementRecordDTO { Amount = 5000, Date = DateTime.Now.AddDays(-4), Description = "bill payment/EKEDC", IsCredit = false, PostedDate = DateTime.Now.AddDays(-4) }
            };

            var response = new PayloadResponse<IEnumerable<StatementRecordDTO>>(true);
            response.SetPayload(records);
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<WalletAccountDTO>> GetWallet(string walletNumber)
        {
            var wallet = new WalletAccountDTO
            {
                Balance = new AccountBalanceDTO
                {
                    BookBalance = 5000000,
                    AvailableBalance = 5000000
                },
                Number = walletNumber,
                Description = "Tier 1 Wallet Account",
                Currency = "NGN",
                Name = "Olanrewaju Okanrende"
            };
            var response = new PayloadResponse<WalletAccountDTO>(true);
            response.SetPayload(wallet);
            return Task.FromResult(response);
        }

        public Task<BasicResponse> ReverseTransaction(string reference, string walletNumber)
        {
            return Task.FromResult(new BasicResponse(true));

        }

        public Task<PayloadResponse<string>> WalletEnquiry(string walletNumber)
        {
            var response = new PayloadResponse<string>(true);
            response.SetPayload("Jane Doe");
            return Task.FromResult(response);
        }

        public Task<BasicResponse> WalletTransfer(TransferRequestDTO walletTransferRequest)
        {
            return Task.FromResult(new BasicResponse(true));

        }
    }
}
