using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.BankingService;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeBankingServicesProcessor : IBankingServicesProcessor
    {
        private readonly IEnumerable<BankAccountDTO> _accounts;
        private readonly IDictionary<string, IEnumerable<BankAccountDTO>> _customerAccounts;
        const string cif1 = "230043034";
        public FakeBankingServicesProcessor()
        {
            _accounts = FakeAccounts();

            _customerAccounts = new Dictionary<string, IEnumerable<BankAccountDTO>>
            {
                {
                    cif1,
                   _accounts
                }
            };
        }

        private static List<BankAccountDTO> FakeAccounts()
        {
            return new List<BankAccountDTO>()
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
                                Name= "Olanrewaju Okanrende" ,
                                PhoneNumber="09089403302",
                                ProductCode="SB202",
                                SolId = "230",
                                RelationshipManagerId = "SN00111",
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
                                Name= "Jane Doe" ,
                                PhoneNumber="09089403302",
                                ProductCode="SB212",
                                SolId = "230",
                                RelationshipManagerId = "SN00112",
                                IsDebitable = false
                            },
                            new BankAccountDTO
                            {
                                Number = "0123456789",
                                Description = "First Current",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 30000,
                                    AvailableBalance = 29950
                                },
                                Name= "Jane Doe" ,
                                PhoneNumber="09089403302",
                                ProductCode="SB212", SolId = "230",
                                RelationshipManagerId = "SN00111",
                                IsDebitable = false
                            },
                            new BankAccountDTO
                            {
                                Number = "2039829001",
                                Description = "First Current",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 500000,
                                    AvailableBalance = 5000000
                                },
                                Name= "Jane Doe" ,
                                PhoneNumber="09089403302",
                                ProductCode="SB212", SolId = "230",
                                RelationshipManagerId = "SN00111",
                                IsDebitable = false
                            },
                             new BankAccountDTO
                            {
                                Number = "2039829002",
                                Description = "First Current",
                                Currency = "NGN",
                                Balance = new AccountBalanceDTO
                                {
                                    BookBalance = 50000,
                                    AvailableBalance = 500000
                                },
                                Name= "Jane Doe" ,
                                PhoneNumber="09089403302",
                                ProductCode="SB212", SolId = "230",
                                RelationshipManagerId = "SN00113",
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
                                Name= "John Doe" ,
                                PhoneNumber="09089403302",
                                ProductCode="SB222", SolId = "230",
                                RelationshipManagerId = "SN00112" ,
                                IsDebitable = false
                            }
                    };
        }

        public Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiryAsync(string accountNumber)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(true);
            response.SetPayload(new NameEnquiryResponseDTO { Name = "John Doe" });
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<BankAccountDTO>> GetAccountAsync(string accountNumber)
        {
            var response = new PayloadResponse<BankAccountDTO>(false);

            var account = _accounts.FirstOrDefault(x => x.Number == accountNumber);
            if (account != null)
            {
                account.Cif = cif1;
                response.IsSuccessful = true;
                response.SetPayload(account);
            }
            else
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = ResponseCodes.ACCOUNT_NOT_FOUND
                };
            }

            return Task.FromResult(response);
        }



        public Task<BasicResponse> TransferAsync(LocalTransferDTO request, string reference)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public Task<PayloadResponse<CustomerDetailsDTO>> GetCustomerAsync(string accountNumber)
        {
            var payload = new CustomerDetailsDTO()
            {
                DateOfBirth = Convert.ToDateTime("10-05-1933"),
                EmailAddress = "jane@doe.com",
                FirstName = "Olanrewaju",
                Gender = "Male",
                LastName = "Okanrende",
                MiddleName = "Opeyemi",
                CustomerId = "230043034",
                PhoneNumber = "080290343212"
            };
            var response = new PayloadResponse<CustomerDetailsDTO>(true);
            response.SetPayload(payload);
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetAccountsAsync(string customerID)
        {
            var response = new PayloadResponse<IEnumerable<BankAccountDTO>>(false);
            if (_customerAccounts.TryGetValue(customerID, out var accounts))
            {
                response.IsSuccessful = true;
                response.SetPayload(accounts);
            }
            else
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = ResponseCodes.ACCOUNT_NOT_FOUND
                };
            }

            return Task.FromResult(response);
        }

        public Task<BasicResponse> AccountsBelongsToCustomer(string customerID, string sourceAccountNumber)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public Task<BasicResponse> AccountsBelongsToCustomer(string customerID, string sourceAccount, string destinationAccount)
        {
            return Task.FromResult(new BasicResponse(true));

        }

        public Task<PayloadResponse<string>> GetBvn(string accountNumber)
        {
            var response = new PayloadResponse<string>(true);
            response.SetPayload("22141234567");

            return Task.FromResult(response);
        }

        public Task<PayloadResponse<IEnumerable<BranchDetailsResponse>>> GetBranches()
        {
            var response = new PayloadResponse<IEnumerable<BranchDetailsResponse>>(true);

            var branches = new List<BranchDetailsResponse>()
            {
                new BranchDetailsResponse{BranchCode = "459", BranchName = "IBADAN APATA BRANCH", StateCode ="19", StateName ="OYO"},
                new BranchDetailsResponse{BranchCode = "241", BranchName = "LAGOS (FED. SECRETRIAT) BRANCH", StateCode ="15", StateName ="LAGOS"},
                new BranchDetailsResponse{BranchCode = "230", BranchName = "Marina", StateCode ="15", StateName ="LAGOS"},
                new BranchDetailsResponse{BranchCode = "191", BranchName = "Iganmu", StateCode ="15", StateName ="LAGOS"},
                new BranchDetailsResponse{BranchCode = "258", BranchName = "DUTSE BRANCH", StateCode ="26", StateName ="JIGAWA"},
                new BranchDetailsResponse{BranchCode = "364", BranchName = "YOLA MARKET BRANCH", StateCode ="04", StateName ="ADAMAWA"}
            };

            response.SetPayload(branches);
            return Task.FromResult(response);
        }
    }
}
