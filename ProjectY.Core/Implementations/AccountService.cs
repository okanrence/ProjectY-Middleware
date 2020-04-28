using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;

namespace ProjectY.Middleware.Core.Implementations
{
    public class AccountService : IAccountService 
    {
        private readonly IAccountLinkingDAO _accountLinkingDAO;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly IOtpService _otpService;
        private readonly IPostBridgeProvider _postBridgeProvider;
        private readonly ILogger<AccountService> _logger;

        public AccountService(
            IBankServiceProvider bankServiceProvider, IOptions<SystemSettings> settingsProvider,
            IMessageProvider messageProvider, IOtpService otpService, IPostBridgeProvider postBridgeProvider,
            IAccountLinkingDAO accountLinkingDAO, ILogger<AccountService> logger
            )
        {
            _accountLinkingDAO = accountLinkingDAO;
            _bankServiceProvider = bankServiceProvider;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _otpService = otpService;
            _postBridgeProvider = postBridgeProvider;
            _logger = logger;
        }
        public async Task<PayloadResponse<VerifyAccountNumberResponseDTO>> VerifyAccountNumber(VerifyAccountNumberRequestDTO request)
        {
            var response = new PayloadResponse<VerifyAccountNumberResponseDTO>();

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, 
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - {sourceModel}");
            };

            var account = new VerifyAccountNumberResponseDTO();

            var accountAlreadyLinked = await _accountLinkingDAO.FindByAccountNumber(request.AccountNumber);
            if (accountAlreadyLinked != null)
            {
                if (accountAlreadyLinked.LinkedStatus == LinkedStatus.Completed)
                {
                    return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            ResponseCodes.ACCOUNT_NOT_ALLOWED,
                            _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_ALLOWED));
                }

                if (accountAlreadyLinked.LinkedStatus == LinkedStatus.initiated)
                {
                    account.AccountName = accountAlreadyLinked.AccountName;
                    account.AccountPhoneNumber = accountAlreadyLinked.AccountPhoneNumber;
                }
            }
            else
            {
                var getAccount = await _bankServiceProvider.GetAccount(request.AccountNumber);

                if (!getAccount.IsSuccessful)
                {
                    return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            getAccount.Error.ErrorCode,
                            _messageProvider.GetMessage(getAccount.Error.ErrorCode));
                }

                //Get the value of the account details.
                var accountDetails = getAccount.GetPayload();

                if (!_settings.PermittedProductCodeTypes.Contains(accountDetails.ProductCode))
                {
                    return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            ResponseCodes.ACCOUNT_NOT_ALLOWED,
                            _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_ALLOWED));
                }

                if (!_settings.PermittedCurrencies.Contains(accountDetails.Currency))
                {
                    return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            ResponseCodes.ACCOUNT_NOT_ALLOWED,
                            _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_ALLOWED));
                }

                account.AccountName = accountDetails.Name;
                account.AccountPhoneNumber = accountDetails.PhoneNumber;
            }

            response.IsSuccessful = true;
            response.SetPayload(account);

            return response;
        }

        public async Task<PayloadResponse<InitiateAccountLinkingResponseDTO>> InitiateAccountLinking(long userId, InitiateAccountLinkingRequestDTO request) 
        {
            var response = new PayloadResponse<InitiateAccountLinkingResponseDTO>();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateAccountLinkingResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - {sourceModel}");
            };

            var validateCardResult = await _postBridgeProvider.ValidateCard(
                                        request.CardAccountNumber, request.CardPanPrefix, 
                                        request.CardPanSurfix, request.CardPin
                                        );

            if (!validateCardResult.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<InitiateAccountLinkingResponseDTO>>(
                        validateCardResult.FaultType, 
                        validateCardResult.Error.ErrorCode, 
                        validateCardResult.Error.Description
                        );
            }

            var accountLinking = new AccountLinking
            {
                UserId = userId,
                AccountNumber = request.CardAccountNumber,
                AccountPhoneNumber = request.CardAccountPhoneNumber,
                LinkedStatus = LinkedStatus.initiated,
                Reference = Guid.NewGuid().ToString(),
                AccountName = request.CardAccountName
            };
            
            await _accountLinkingDAO.Add(accountLinking);
            
            await _otpService.SendOtp(request.CardAccountPhoneNumber, OtpPurpose.ACCOUNT_LINKING);

            response.SetPayload(new InitiateAccountLinkingResponseDTO  { Reference = accountLinking.Reference });
            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> CompleteAccountLinking(CompleteAccountLinkingRequestDTO request)
        {
            var response = new BasicResponse();
            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - {sourceModel}");
            };

            var accountLinking = await _accountLinkingDAO.FindByReference(request.Reference);
            if (accountLinking == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.REQUEST_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
            }

            if (accountLinking.LinkedStatus == LinkedStatus.Completed)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.ACCOUNT_ALREADY_LINKED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_ALREADY_LINKED));
            }

            var validationResponse = await _otpService.ValidateOtp(accountLinking.AccountPhoneNumber, request.OTP, OtpPurpose.ACCOUNT_LINKING);
            if (!validationResponse.IsSuccessful)
            {
                return validationResponse;
            };

            accountLinking.LinkedStatus = LinkedStatus.Completed;
            await _accountLinkingDAO.Update(accountLinking);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<List<AccountDetailsDTO>>> GetLinkedAccountDetails(long userId)
        {
            var response = new PayloadResponse<List<AccountDetailsDTO>>();

            var linkedAccounts = await _accountLinkingDAO.FindByUserId(userId);

            if (linkedAccounts == null)
            {
                return ErrorResponse.Create<PayloadResponse<List<AccountDetailsDTO>>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.NO_LINKED_ACCOUNT,
                        _messageProvider.GetMessage(ResponseCodes.NO_LINKED_ACCOUNT));
            }

            var getAccountDetailsTask = linkedAccounts.Select(account =>
            {
                return _bankServiceProvider.GetAccount(account.AccountNumber);
            });

            var linkedAccountDetails = await Task.WhenAll(getAccountDetailsTask);

            List<AccountDetailsDTO> accountDetailsDTOs = new List<AccountDetailsDTO>();

            foreach (var account in linkedAccountDetails)
            {
                if (!account.IsSuccessful)
                {
                    return ErrorResponse.Create<PayloadResponse<List<AccountDetailsDTO>>>(
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            account.Error.ErrorCode,
                            _messageProvider.GetMessage(account.Error.ErrorCode));
                }

                var accountPayload = account.GetPayload();
                accountDetailsDTOs.Add(new AccountDetailsDTO
                {
                    AccountName = accountPayload.Name,
                    AvailableBalance = accountPayload.Balance.AvailableBalance,
                    BookBalance = accountPayload.Balance.BookBalance
                });
            }

            response.IsSuccessful = true;
            response.SetPayload(accountDetailsDTOs);
            return response;
        }

    }
}
