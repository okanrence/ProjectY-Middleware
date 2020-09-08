using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Processors.BankingService
{

    public class BankingServicesProcessor : IBankingServicesProcessor
    {
        private readonly HttpClient _client;
        private readonly BankingServiceSettings _fiSettings;
        private readonly SystemSettings _settings;
        readonly ILogger _logger;
        internal const string _prefix = "FI";

        public BankingServicesProcessor(IOptions<BankingServiceSettings> fiSettingProvider, IHttpClientFactory factory, ILogger<BankingServicesProcessor> logger, IOptions<SystemSettings> settingsProvider)
        {
            _fiSettings = fiSettingProvider.Value;
            _client = factory.CreateClient("HttpMessageHandler");
            BuildFiClient();
            _logger = logger;
            _settings = settingsProvider.Value;
        }

        private void BuildFiClient()
        {
            _client.BaseAddress = new Uri(_fiSettings.BaseAddress);
            _client.DefaultRequestHeaders.Add("AppId", _fiSettings.AppId);
            _client.DefaultRequestHeaders.Add("AppKey", _fiSettings.AppKey);
        }

        protected async Task<T> PostMessage<T, U>(U request, string path)
        {
            var input = Util.SerializeAsJson(request);
            _logger.LogInformation($"REQUEST: {input}");
            var message = new StringContent(input, Encoding.UTF8, "application/json");
            var rawResponse = await _client.PostAsync(path, message);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"FI Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure"); //TODO: Replace with gateway error
            }
            return Util.DeserializeFromJson<T>(body);
        }

        public async Task<PayloadResponse<BankAccountDTO>> GetAccountAsync(string accountNumber)
        {
            var request = new AccountDetailsRequest(_settings.CountryId, accountNumber)
            {
                RequestId = GenerateReference()
            };

            var response = new PayloadResponse<BankAccountDTO>(false);
            var serviceResponse = await PostMessage<AccountDetailsResponse, AccountDetailsRequest>(request, "account/get-account-details");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var account = serviceResponse.Account;
            var result = new BankAccountDTO
            {
                Cif = account.CustomerId,
                Number = account.AccountNumber,
                Currency = account.CurrencyCode,
                Description = account.Product,
                Name = account.AccountName,
                Balance = new AccountBalanceDTO
                {
                    AvailableBalance = account.AvailableBalance,
                    BookBalance = account.BookBalance
                },
                RelationshipManagerId = account.RelationshipManagerId,
                SolId = account.BranchCode,
                IsDebitable = true
            };

            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }


        private static string GenerateReference()
        {
            return Guid.NewGuid().ToString();
        }

        public async Task<PayloadResponse<NameEnquiryResponseDTO>> AccountEnquiryAsync(string accountNumber)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(false);
            var request = new NameEnquiryRequest(_settings.CountryId, accountNumber)
            {
                RequestId = GenerateReference()
            };

            var serviceResponse = await PostMessage<NameEnquiryResponse, NameEnquiryRequest>(request, "enquiry/name-enquiry");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            response.IsSuccessful = true;
            response.SetPayload(new NameEnquiryResponseDTO { Name = serviceResponse.AccountName });
            return response;
        }

        public async Task<BasicResponse> TransferAsync(LocalTransferDTO request, string reference)
        {
            var response = new BasicResponse(false);
            var payload = new IntraBankTransferRequest(_settings.CountryId)
            {
                Amount = request.Amount,
                SourceAccountNumber = request.SourceAccountId,
                DestinationAccountNumber = request.DestinationAccountId,
                ClientReferenceId = reference.ToString(),
                RequestId = GenerateReference(),
                Narration = request.Narration

            };
            try
            {
                var serviceResponse = await PostMessage<BaseResponse, IntraBankTransferRequest>(payload, "transaction/post-single-transaction");
                if (!serviceResponse.IsSuccessful())
                {
                    response.Error = new ErrorResponse
                    {
                        ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                    };
                    return response;
                }
                response.IsSuccessful = true;

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("FI CLIENT FAILURE", ex);
                response.Error = new ErrorResponse
                {
                    ErrorCode = ResponseCodes.GENERAL_ERROR
                };
                return response;
            }
        }

        public async Task<PayloadResponse<CustomerDetailsDTO>> GetCustomerAsync(string accountNumber)
        {
            var request = new CustomerDetailsRequest(_settings.CountryId, accountNumber)
            {
                RequestId = GenerateReference()
            };

            var response = new PayloadResponse<CustomerDetailsDTO>(false);
            var serviceResponse = await PostMessage<CustomerDetailsResponse, CustomerDetailsRequest>(request, "customer/get-customer-details-with-account-number");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var result = new CustomerDetailsDTO
            {
                DateOfBirth = serviceResponse.DateOfBirth,
                EmailAddress = serviceResponse.Email,
                FirstName = serviceResponse.FirstName,
                Gender = serviceResponse.Gender,
                LastName = serviceResponse.LastName,
                MiddleName = serviceResponse.MiddleName,
                PhoneNumber = serviceResponse.MobileNo
            };

            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetAccountsAsync(string customerID)
        {
            var request = new CustomerAccountsRequest(_settings.CountryId, customerID)
            {
                RequestId = GenerateReference()
            };
            var response = new PayloadResponse<IEnumerable<BankAccountDTO>>(false);
            var serviceResponse = await PostMessage<CustomerAccountsResponse, CustomerAccountsRequest>(request, "customer/get-customer-accounts");

            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            var result = new List<BankAccountDTO>();
            foreach (var item in serviceResponse.Accounts)
            {
                result.Add(new BankAccountDTO
                {
                    Number = item.AccountNumber,
                    Currency = item.CurrencyCode,
                    Description = item.Product,
                    Name = item.AccountName,
                    Balance = new AccountBalanceDTO
                    {
                        AvailableBalance = item.AvailableBalance,
                        BookBalance = item.BookBalance
                    },
                    RelationshipManagerId = item.RelationshipManagerId,
                    IsDebitable = true
                });

            }
            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }

        public async Task<BasicResponse> AccountsBelongsToCustomer(string customerID, string accountNumber)
        {
            var request = new AccountDetailsRequest(_settings.CountryId, accountNumber)
            {
                RequestId = GenerateReference()
            };
            var response = new BasicResponse(false);
            var serviceResponse = await PostMessage<AccountDetailsResponse, AccountDetailsRequest>(request, "account/get-account-details");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            response.IsSuccessful = serviceResponse.Account?.CustomerId == customerID;
            return response;
        }

        public async Task<BasicResponse> AccountsBelongsToCustomer(string customerID, string sourceAccount, string destinationAccount)
        {
            var request = new CustomerAccountsRequest(_settings.CountryId, customerID)
            {
                RequestId = GenerateReference()
            };
            var response = new BasicResponse(false);
            var serviceResponse = await PostMessage<CustomerAccountsResponse, CustomerAccountsRequest>(request, "customer/get-customer-accounts");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            var exists = serviceResponse.Accounts.Any(a => a.AccountNumber == sourceAccount) &&
                serviceResponse.Accounts.Any(a => a.AccountNumber == destinationAccount);
            response.IsSuccessful = exists;
            return response;
        }

        public async Task<PayloadResponse<string>> GetBvn(string accountNumber)
        {
            var response = new PayloadResponse<string>(false);
            var request = new BvnRequest(_settings.CountryId, accountNumber)
            {
                RequestId = GenerateReference()
            };

            var serviceResponse = await PostMessage<BvnResponse, BvnRequest>(request, "account/get-bvn-with-account-number");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            response.IsSuccessful = true;
            response.SetPayload(serviceResponse.Bvn);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BranchDetailsResponse>>> GetBranches()
        {
            var response = new PayloadResponse<IEnumerable<BranchDetailsResponse>>(false);
            var request = new BranchesRequest(_settings.CountryId)
            {
                RequestId = _fiSettings.RequestId
            };

            var serviceResponse = await PostMessage<BranchesResponse, BranchesRequest>(request, "enquiry/get-branches");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var branches = serviceResponse.Branches.Select(x => new BranchDetailsResponse
            {
                BranchCode = x.BranchCode,
                BranchName = x.BranchName,
                StateCode = x.StateCode,
                StateName = x.StateName
            });

            response.IsSuccessful = true;
            response.SetPayload(branches);
            return response;
        }
    }
}
