using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeBankServiceProvider : IBankServiceProvider
    {
        private static IDictionary<string, IEnumerable<BankAccountDTO>> _accounts;

        public FakeBankServiceProvider()
        {
            BuildMockData();
        }

        #region"MockData"
        public void BuildMockData()
        {
            _accounts = new Dictionary<string, IEnumerable<BankAccountDTO>>
            {
                {
                    "C001",
                    new[]
                    {
                            new BankAccountDTO
                            {
                                Number = "0013456789",
                                Description = "First Savings",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 125000,
                                    AvailableBalance = 125000
                                },
                                IsDebitable = true
                            },
                            new BankAccountDTO
                            {
                                Number = "0016543210",
                                Description = "First Current",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 4000,
                                    AvailableBalance = 3950
                                },
                                IsDebitable = true
                            },
                             new BankAccountDTO
                            {
                                Number = "0016543872",
                                Description = "First Current",
                                Currency = "USD",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 4000,
                                    AvailableBalance = 3950
                                },
                                IsDebitable = false
                            }
                    }
                },

                {
                    "C002",
                    new[]
                    {
                            new BankAccountDTO
                            {
                                Number = "0023456789",
                                Description = "First Savings",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 125000,
                                    AvailableBalance = 125000
                                },
                                IsDebitable = true
                            },
                            new BankAccountDTO
                            {
                                Number = "0026543210",
                                Description = "First Current",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 4000,
                                    AvailableBalance = 3950
                                },
                                IsDebitable = true
                            }
                    }
                }


            };
        }
        #endregion

        public Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiry(string accountNumber)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(true);
            response.SetPayload( new NameEnquiryResponseDTO { Name = "Test Account" });
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetAccounts(string customerID)
        {
            var response = new PayloadResponse<IEnumerable<BankAccountDTO>>(false);
           
            if (_accounts.TryGetValue(customerID, out var accounts))
            {
                response.IsSuccessful = true;
                response.SetPayload(accounts);
            }
            else
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = string.Empty
                };
            }

            return Task.FromResult(response);
        }

       

        public Task<BasicResponse> Transfer(TransferRequestDTO request, string reference)
        {
            return Task.FromResult(new BasicResponse(true));
        }
    }
}
