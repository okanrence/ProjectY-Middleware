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
    public class AccountLinkingService : IAccountLinkingService 
    {
        private readonly IAccountLinkingDAO _accountLinkingDAO;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly IOtpService _otpService;
        private readonly IPostBridgeProvider _postBridgeProvider;
        private readonly ILogger<AccountLinkingService> _logger;

        public AccountLinkingService(
            IBankServiceProvider bankServiceProvider, IOptions<SystemSettings> settingsProvider,
            IMessageProvider messageProvider, IOtpService otpService, IPostBridgeProvider postBridgeProvider,
            IAccountLinkingDAO accountLinkingDAO, ILogger<AccountLinkingService> logger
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
        public async Task<PayloadResponse<VerifyAccountNumberResponseDTO>> VerifyAccountNumber(string accountNumber)
        {
            var response = new PayloadResponse<VerifyAccountNumberResponseDTO>();

            if (String.IsNullOrEmpty(accountNumber))
            {
                return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER, 
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Account Number.");
            };

            var result = await _bankServiceProvider.GetAccount(accountNumber);

            if (!result.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        result.Error.ErrorCode,
                        _messageProvider.GetMessage(result.Error.ErrorCode));
            }

            //Get the value of the account details.
            var accountDetails = result.GetPayload();

            if (!_settings.PermittedProductCodeTypes.Contains(accountDetails.ProductCode))
            {
                return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.ACCOUNT_NOT_AllOWED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_AllOWED));
            }

            if (!_settings.PermittedCurrencies.Contains(accountDetails.Currency))
            {
                return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.ACCOUNT_NOT_AllOWED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_AllOWED));
            }

            var account = new VerifyAccountNumberResponseDTO()
            {
                AccountName = accountDetails.Name,
                AccountPhoneNumber = accountDetails.PhoneNumber
            };

            response.IsSuccessful = true;
            response.SetPayload(account);

            return response;
        }

        public async Task<PayloadResponse<object>> InitiateAccountLinking(long userId, InitiateAccountLinkingRequestDTO request) 
        {
            var response = new PayloadResponse<object>();

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<object>>(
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
                return ErrorResponse.Create<PayloadResponse<object>>(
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
                Reference = Guid.NewGuid().ToString()
            };
            
            var ticket = _accountLinkingDAO.Begin();
            try
            {
                await _accountLinkingDAO.Add(accountLinking);
                ticket.Commit();
            }
            catch (Exception e)
            {
                _logger.LogError(e, 
                    "Error completing initiate account linking for user with account name {0}", 
                    new { request.CardAccountNumber }
                    );
                ticket.Rollback();
                return ErrorResponse.Create<PayloadResponse<object>>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }

            await _otpService.SendOtp(request.CardAccountPhoneNumber, OtpPurpose.ACCOUNT_LINKING);

            response.SetPayload(new { reference = accountLinking.Reference });
            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> CompleteAccountLinking(CompleteAccountLinkingRequestDTO request)
        {
            try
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
                            FaultMode.CLIENT_INVALID_ARGUMENT,
                            ResponseCodes.NO_LINKING_INITIATED,
                            _messageProvider.GetMessage(ResponseCodes.NO_LINKING_INITIATED));
                }

                var validationResponse = await _otpService.ValidateOtp(accountLinking.AccountPhoneNumber, request.OTP, OtpPurpose.ACCOUNT_LINKING);
                if (!validationResponse.IsSuccessful)
                {
                    return validationResponse;
                };

                accountLinking.LinkedStatus = LinkedStatus.linked;
                await _accountLinkingDAO.Update(accountLinking);

                response.IsSuccessful = true;
                return response;
            }
            catch (Exception e)
            {
                _logger.LogError(e,
                            "Error while completing account linking for user with account linking reference {0}",
                            new { request.Reference }
                            );
                return ErrorResponse.Create<PayloadResponse<object>>(FaultMode.SERVER,
                        ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }
        }

    }
}
