using System;
using System.Collections.Generic;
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
    public class WalletService : IWalletService
    {
        private readonly IAccountLinkingDAO _accountLinkingDAO;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IWalletServiceProvider _walletServiceProvider;
        private readonly IUserDAO _userDAO;

        public WalletService(
            IBankServiceProvider bankServiceProvider, IOptions<SystemSettings> settingsProvider,
            IMessageProvider messageProvider, IAccountLinkingDAO accountLinkingDAO,
            ICryptoProvider cryptoProvider, IWalletServiceProvider walletServiceProvider,
            IUserDAO userDAO
            )
        {
            _accountLinkingDAO = accountLinkingDAO;
            _bankServiceProvider = bankServiceProvider;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _cryptoProvider = cryptoProvider;
            _walletServiceProvider = walletServiceProvider;
            _userDAO = userDAO;
        }
        public async Task<BasicResponse> FundWallet(long userId, FundWalletRequestDTO request)
        {
            var response = new BasicResponse();
            decimal.TryParse(request.Amount, out decimal transactionAmount);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<VerifyAccountNumberResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - {sourceModel}");
            };

            var user = await _userDAO.FindById(userId);

            var verifyTransactionPin = await _cryptoProvider.AreEqual(request.TransactionPin, user.Pin, user.PinSalt);
            if (!verifyTransactionPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));
            }

            var validSourceAccount = await _accountLinkingDAO.FindByAccountNumber(request.SourceAccountNumber);
            if (validSourceAccount == null || validSourceAccount.LinkedStatus != LinkedStatus.Completed)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.ACCOUNT_NOT_ALLOWED,
                        _messageProvider.GetMessage(ResponseCodes.ACCOUNT_NOT_ALLOWED));
            }

            var transferRequest = new TransferRequestDTO
            {
                SourceAccountId = request.SourceAccountNumber,
                DestinationAccountId = _settings.SuspenseAccount,
                Amount = transactionAmount,
                Narration = request.Narration
            };

            var transactionReference = Guid.NewGuid().ToString();

            var debitAccountTransaction = await _bankServiceProvider.Transfer(transferRequest, transactionReference);
            if (!debitAccountTransaction.IsSuccessful)
            {
                return debitAccountTransaction;
            }

            var fundWalletTransaction = await _walletServiceProvider.FundWallet(
                                                user.PhoneNumber, transactionAmount, 
                                                request.Narration, transactionReference
                                                );
            if (!fundWalletTransaction.IsSuccessful)
            {
                return fundWalletTransaction;
            }

            response.IsSuccessful = true;
            return response;        
        }
    }
}
