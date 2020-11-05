using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Shared.Enums;

namespace ProjectY.Middleware.Core.Implementations
{
    public class AccountService : CommonServices, IAccountService
    {
        private readonly IBankingServicesProcessor _bankServiceProvider;
        private readonly IAccountExclusionDAO _accountExclusionDAO;
        private readonly IStatementProcessor _statementProcessor;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<AccountService> _logger;
        private readonly IUserDAO _userDAO;
        private readonly INotificationService _notificationService;
        private readonly IAdService _adService;
        private readonly ICacheProvider _cacheProvider;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;

        public AccountService(
            IBankingServicesProcessor bankServiceProvider, IOptions<SystemSettings> settingsProvider, IAccountExclusionDAO accountExclusionDAO,
            IStatementProcessor statementProcessor, IMessageProvider messageProvider, ILogger<AccountService> logger, IUserDAO userDAO, INotificationService notificationService,
            ISecretQuestionDAO secretQuestionDAO, ICryptoProvider cryptoProvider, IAdService adService, ICacheProvider cacheProvider, ICacheOptionsProvider cacheOptionsProvider
            ) : base(secretQuestionDAO, messageProvider, logger, cryptoProvider)
        {
            _bankServiceProvider = bankServiceProvider;
            _accountExclusionDAO = accountExclusionDAO;
            _statementProcessor = statementProcessor;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _logger = logger;
            _userDAO = userDAO;
            _notificationService = notificationService;
            _adService = adService;
            _cacheProvider = cacheProvider;
            _cacheOptionsProvider = cacheOptionsProvider;
        }

        public async Task<BasicResponse> AddExclusionAsync(AccountExclusionRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");


            var response = new BasicResponse(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }


            var existingExclusion = await _accountExclusionDAO.Find(userId, request.AccountNumber);

            if (existingExclusion != null)
            {
                if (existingExclusion.IsActive)
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_REQUEST_STATE, _messageProvider.GetMessage(ResponseCodes.INVALID_REQUEST_STATE));
                }
                else
                {
                    existingExclusion.IsActive = true;
                    existingExclusion.DateUpdated = DateTime.Now;
                    await _accountExclusionDAO.Update(existingExclusion);
                    response.IsSuccessful = true;
                }

            }
            else
            {
                var user = await _userDAO.Find(userId);

                var accountDetailsResponse = await _bankServiceProvider.GetAccountAsync(request.AccountNumber);

                if (!accountDetailsResponse.IsSuccessful)
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, accountDetailsResponse.Error.ErrorCode, _messageProvider.GetMessage(accountDetailsResponse.Error.ErrorCode));
                }

                if (!string.Equals(user.Cif, accountDetailsResponse.GetPayload().Cif))
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.ACCOUNT_MISMATCH, _messageProvider.GetMessage(ResponseCodes.ACCOUNT_MISMATCH));
                }


                var exclusion = new AccountExclusion
                {
                    AccountNumber = request.AccountNumber,
                    IsActive = true,
                    UserId = userId
                };

                await _accountExclusionDAO.Add(exclusion);
                response.IsSuccessful = true;
            }

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BankAccountDTO>>> GetUserAccountsAsync(long userId)
        {
            _logger.LogInformation($"{nameof(userId)} => {userId}");


            var response = new PayloadResponse<IEnumerable<BankAccountDTO>>(false);

            var user = await _userDAO.Find(userId);

            //user.EmailAddress = "olanrewaju.o.okanrende@firstbanknigeria.com";
            //await _notificationService.SendNotification(user, NotificationType.AccountOpening, NotificationMode.Email);

            //var cacheOptions = _cacheOptionsProvider.GetOptions(CacheEnum.PrefetchedAccounts);
            //var cacheKey = $"{cacheOptions.Identifier}-{userId}";
            //var cachedAccounts = await _cacheProvider.Get<IEnumerable<BankAccountDTO>>(cacheKey);

            //if (cachedAccounts != null)
            //{
            //    response.SetPayload(cachedAccounts);
            //    response.IsSuccessful = true;
            //    return response;
            //}



            var accountsResponse = await _bankServiceProvider.GetAccountsAsync(user.Cif);
            if (!accountsResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BankAccountDTO>>>(FaultMode.INVALID_OBJECT_STATE, accountsResponse.Error.ErrorCode, _messageProvider.GetMessage(accountsResponse.Error.ErrorCode));
            }

            var accounts = accountsResponse.GetPayload();

            var excludedAccounts = await _accountExclusionDAO.Find(userId);
            var result = accounts.Where(p => !excludedAccounts.Any(p2 => p2.AccountNumber == p.Number));

            foreach (var item in result)
            {
                if (string.IsNullOrEmpty(item.RelationshipManagerId)) continue;

                await AppendAccountOfficer(item);
            };


            response.IsSuccessful = true;
            response.SetPayload(result);
            return response;
        }

        private async Task AppendAccountOfficer(BankAccountDTO item)
        {
            item.RmDetails = new RmDetails();

            var rmCacheOptions = _cacheOptionsProvider.GetOptions(CacheEnum.RelationshipManager);

            var cachedRmDetails = await _cacheProvider.Get<RmDetails>($"{rmCacheOptions.Identifier}-{item.RelationshipManagerId}");
            if (cachedRmDetails != null)
            {
                item.RmDetails.Name = cachedRmDetails.Name;
                item.RmDetails.Phone = cachedRmDetails.Phone;
                item.RmDetails.Email = cachedRmDetails.Email;
            }
            else
            {
                var rmDetailsResponse = new PayloadResponse<RmDetails>(false);
                //try
                //{
                    rmDetailsResponse = await _adService.GetStaffDetails(item.RelationshipManagerId);

                //}
                //catch (Exception ex)
                //{
                //    _logger.LogError("Failed to Get Account Officer Details", ex);
                //}

                if (rmDetailsResponse.IsSuccessful)
                {
                    var rmDetails = rmDetailsResponse.GetPayload();

                    item.RmDetails.Name = rmDetails.Name;
                    item.RmDetails.Phone = rmDetails.Phone;
                    item.RmDetails.Email = rmDetails.Email ?? _settings.FirstContactEmail;

                    await _cacheProvider.Set($"{rmCacheOptions.Identifier}-{item.RelationshipManagerId}", rmDetails, rmCacheOptions);
                }
            }
        }

        public async Task<BasicResponse> RemoveExclusionAsync(AccountExclusionRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var validateAnswerResponse = await ValidateAnswer(request.Answer);
            if (!validateAnswerResponse.IsSuccessful)
            {
                return validateAnswerResponse;
            }

            var existingExclusion = await _accountExclusionDAO.Find(userId, request.AccountNumber);

            if (existingExclusion == null)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_REQUEST_STATE, _messageProvider.GetMessage(ResponseCodes.INVALID_REQUEST_STATE));
            }
            if (!existingExclusion.IsActive)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.INVALID_REQUEST_STATE, _messageProvider.GetMessage(ResponseCodes.INVALID_REQUEST_STATE));
            }

            existingExclusion.IsActive = false;
            existingExclusion.DateUpdated = DateTime.Now;
            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> SendStatement(long userId, StatementRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var isValidStartDate = DateTime.TryParse(request.StartDate, out var dtStartDate);
            var isValidEndDate = DateTime.TryParse(request.EndDate, out var dtEndDate);

            if (!(isValidStartDate && isValidEndDate))
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<StatementRecordDTO>>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                       ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Date");

            }
            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.EmailAddress))
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<StatementRecordDTO>>>(FaultMode.INVALID_OBJECT_STATE,
                      ResponseCodes.NO_EMAIL, _messageProvider.GetMessage(ResponseCodes.NO_EMAIL));
            }
            if (!(await _bankServiceProvider.AccountsBelongsToCustomer(user.Cif, request.AccountNumber)).IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<StatementRecordDTO>>>(FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH, _messageProvider.GetMessage(ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH));
            }

            var response = await _statementProcessor.SendStatement(request.AccountNumber, user.EmailAddress, dtStartDate, dtEndDate);

            if (!response.IsSuccessful)
            {
                response.Error.Description = _messageProvider.GetMessage(response.Error.ErrorCode);
            }
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetStatement(long userId, StatementRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var isValidStartDate = DateTime.TryParse(request.StartDate, out var dtStartDate);
            var isValidEndDate = DateTime.TryParse(request.EndDate, out var dtEndDate);

            if (!(isValidStartDate && isValidEndDate))
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<StatementRecordDTO>>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                       ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Date");

            }
            var user = await _userDAO.Find(userId);

            if (!(await _bankServiceProvider.AccountsBelongsToCustomer(user.Cif, request.AccountNumber)).IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<StatementRecordDTO>>>(FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH, _messageProvider.GetMessage(ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH));
            }

            var response = await _statementProcessor.GetStatement(request.AccountNumber, dtStartDate, dtEndDate);

            if (!response.IsSuccessful)
            {
                response.Error.Description = _messageProvider.GetMessage(response.Error.ErrorCode);
            }
            return response;

        }



        public async Task<PayloadResponse<IEnumerable<StatementRecordDTO>>> GetStatement(long userId, string accountNumber)
        {
            _logger.LogInformation($"AccountNumber : {accountNumber}");

            var user = await _userDAO.Find(userId);

            if (!(await _bankServiceProvider.AccountsBelongsToCustomer(user.Cif, accountNumber)).IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<StatementRecordDTO>>>(FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH, $"{_messageProvider.GetMessage(ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH)}");
            }

            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddDays(_settings.StatementOffset);

            var response = await _statementProcessor.GetStatement(accountNumber, startDate, endDate);

            if (!response.IsSuccessful)
            {
                response.Error.Description = _messageProvider.GetMessage(response.Error.ErrorCode);
            }
            return response;
        }

        public async Task<PayloadResponse<TransactionDetailsDTO>> GetTransactionDetails(long userId, string tranId, string tranDate, string accountNnumber)
        {

            var response = await _statementProcessor.GetTransactionDetails(tranId, tranDate, accountNnumber);

            if (!response.IsSuccessful)
            {
                response.Error.Description = _messageProvider.GetMessage(response.Error.ErrorCode);
            }
            return response;
        }

        public async Task<PayloadResponse<PdfStatementResponseDTO>> GetPdfStatement(long userId, StatementRequestDTO request)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var isValidStartDate = DateTime.TryParse(request.StartDate, out var dtStartDate);
            var isValidEndDate = DateTime.TryParse(request.EndDate, out var dtEndDate);

            if (!(isValidStartDate && isValidEndDate))
            {
                return ErrorResponse.Create<PayloadResponse<PdfStatementResponseDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT,
                       ResponseCodes.INVALID_INPUT_PARAMETER, $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Date");

            }
            var user = await _userDAO.Find(userId);

            if (!(await _bankServiceProvider.AccountsBelongsToCustomer(user.Cif, request.AccountNumber)).IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<PdfStatementResponseDTO>>(FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH, _messageProvider.GetMessage(ResponseCodes.ACCOUNT_CUSTOMER_MISMATCH));
            }

            var response = await _statementProcessor.GetPdfStatement(request.AccountNumber, dtStartDate, dtEndDate);

            if (!response.IsSuccessful)
            {
                response.Error.Description = _messageProvider.GetMessage(response.Error.ErrorCode);
            }
            return response;
        }
    }
}
