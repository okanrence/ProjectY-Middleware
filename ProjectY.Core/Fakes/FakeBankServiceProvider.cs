using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeBankServiceProvider : IBankServiceProvider
    {
        private static IEnumerable<BankAccountDTO> _accounts;

        public FakeBankServiceProvider()
        {
            BuildMockData();
        }

        #region"MockData"
        public void BuildMockData()
        {
            _accounts = new List<BankAccountDTO>()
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
                                ProductCode="SB202"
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
                                ProductCode="SB212"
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
                                ProductCode="SB222"
                            }
                    };

        }
        #endregion

        public Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiry(string accountNumber)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(true);
            response.SetPayload(new NameEnquiryResponseDTO { Name = "John Doe" });
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<BankAccountDTO>> GetAccount(string accountNumber)
        {
            var response = new PayloadResponse<BankAccountDTO>(false);

            var account = _accounts.FirstOrDefault(x => x.Number == accountNumber);
            if (account != null)
            {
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



        public Task<BasicResponse> Transfer(TransferRequestDTO request, string reference)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public Task<PayloadResponse<CustomerDetailsDTO>> GetCustomer(string accountNumber)
        {
            var payload = new CustomerDetailsDTO()
            {
                DateOfBirth = Convert.ToDateTime("10-05-1933"),
                 EmailAddress = "jane@doe.com",
                FirstName = "OLanrewaju",
                Gender = "Male",
                LastName = "Okanrende",
                MiddleName = "Opeyemi",
                PhoneNumber = "080290343212"
            };
            var response = new PayloadResponse<CustomerDetailsDTO>(true);
            response.SetPayload(payload);
            return Task.FromResult(response);
        }
    }
}
