using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.FIP;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class TransferService : ITransferService
    {
        private readonly IMessageProvider _messageProvider;
        private readonly IBankServiceProvider _bankServiceProvider;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IUserDAO _userDAO;
        private readonly ITransferDAO _transferDAO;
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly IFipServiceProvider _fipServiceProvider;
        private readonly ICacheProvider _cacheProvider;
        private readonly SystemSettings _settings;

        public TransferService(IMessageProvider messageProvider, IBankServiceProvider bankServiceProvider,
                               ICryptoProvider cryptoProvider, IUserDAO userDAO, ITransferDAO transferDAO, IBeneficiaryDAO beneficiaryDAO, 
                               IFipServiceProvider fipServiceProvider, IOptions<SystemSettings> options, ICacheProvider cacheProvider)
        {
            _messageProvider = messageProvider;
            _bankServiceProvider = bankServiceProvider;
            _cryptoProvider = cryptoProvider;
            _userDAO = userDAO;
            _transferDAO = transferDAO;
            _beneficiaryDAO = beneficiaryDAO;
            _fipServiceProvider = fipServiceProvider;
            _cacheProvider = cacheProvider;
            _settings = options.Value;
        }

        public async Task<BasicResponse> Transfer(AuthenticatedTransferRequest request, long userId)
        {
            var response = new BasicResponse(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            var transfer = new Transfer
            {
                UserId = userId,
                SourceAccountNumber = request.SourceAccountId,
                DestinationAccountNumber = request.DestinationAccountId,
                DestinationBankCode = request.DestinationBankCode,
                Amount = request.Amount,
                Narration = request.Narration,
                ClientReference = request.ClientReference,
                TransferStatus = TransferStatus.Started,
                TransferType = TransferType.IntraBankTransfer,
                DateCreated = DateTime.Now,
                ServerReference = GenerateServerReference()
            };

            transfer.Id = await _transferDAO.Add(transfer);

            var verifyPin = await _cryptoProvider.AreEqual(request.Pin, user.Pin, user.PinSalt);
            if (verifyPin)
            {
                transfer.TransferStatus = TransferStatus.Failed;
                transfer.ErrorCode = ResponseCodes.INCORRECT_TRANSACTION_PIN;
                await _transferDAO.Update(transfer);

                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }
            BasicResponse transferResponse;
            if (request.DestinationBankCode == _settings.FbnBankCode)
            {
                transferResponse = await ProcessLocalTransfer(request, transfer.ServerReference);
            }
            else
            {
                transferResponse = await ProcessExternalTransfer(request, transfer.ServerReference);
            }

            if (!transferResponse.IsSuccessful)
            {
                transfer.TransferStatus = TransferStatus.Failed;
                transfer.ErrorCode = transferResponse.Error.ErrorCode;
                await _transferDAO.Update(transfer);

                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, transferResponse.Error.ErrorCode, _messageProvider.GetMessage(transferResponse.Error.ErrorCode));
            }

            if (request.SaveBeneficiary)
            {
                var beneficiary = new Beneficiary
                {
                    UserId = userId,
                    AccountId = request.DestinationAccountId,
                    AccountName = request.DestinationAccountName,
                    BankCode = request.DestinationBankCode,
                    IsActive = true,
                    DateCreated = DateTime.Now,
                    Reference = Guid.NewGuid().ToString()
                };

                await _beneficiaryDAO.Add(beneficiary);
            }

            transfer.TransferStatus = TransferStatus.Successful;
            await _transferDAO.Update(transfer);

            response.IsSuccessful = true;
            return response;

            async Task<BasicResponse> ProcessLocalTransfer(AuthenticatedTransferRequest request, long serveReference)
            {
                var tranferRequest = new LocalTransferDTO
                {
                    Amount = request.Amount,
                    SourceAccountId = request.SourceAccountId,
                    DestinationAccountId = request.DestinationAccountId,
                    Narration = request.Narration
                };

                var transferResponse = await _bankServiceProvider.Transfer(tranferRequest, serveReference);
                return transferResponse;
            }

            async Task<BasicResponse> ProcessExternalTransfer(AuthenticatedTransferRequest request, long serverReference)
            {
                var sourceAccountDetailsResponse = await _bankServiceProvider.GetAccount(request.SourceAccountId);

                if (!sourceAccountDetailsResponse.IsSuccessful)
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, sourceAccountDetailsResponse.Error.ErrorCode, _messageProvider.GetMessage(sourceAccountDetailsResponse.Error.ErrorCode));
                }
                var sourceAccountDetails = sourceAccountDetailsResponse.GetPayload();
                var tranferRequest = new ExternalTransferDTO
                {
                    Amount = request.Amount,
                    SourceAccountNumber = request.SourceAccountId,
                    SourceAccountCif = user.Cif,
                    SourceAccountName = sourceAccountDetails.Name,
                    Reference = serverReference,
                    SourceAccountSolId = sourceAccountDetails.SolId,
                    BeneficiaryAccountNumber = request.DestinationAccountId,
                    BeneficiaryBankCode = request.DestinationBankCode,
                    BeneficiaryName = request.DestinationAccountName,
                    Narration = request.Narration
                };

                var transferResponse = await _fipServiceProvider.Transfer(tranferRequest);
                return transferResponse;
            }
        }



        public async Task<BasicResponse> SelfTransfer(TransferRequest request, long userId)
        {
            var response = new BasicResponse(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var transfer = new Transfer
            {
                UserId = userId,
                SourceAccountNumber = request.SourceAccountId,
                DestinationAccountNumber = request.DestinationAccountId,
                DestinationBankCode = request.DestinationBankCode,
                Amount = request.Amount,
                Narration = request.Narration,
                ClientReference = request.ClientReference,
                TransferStatus = TransferStatus.Started,
                TransferType = TransferType.IntraBankTransfer,
                DateCreated = DateTime.Now,
                ServerReference = GenerateServerReference()
            };

            transfer.Id = await _transferDAO.Add(transfer);

            var tranferRequest = new LocalTransferDTO
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountId,
                DestinationAccountId = request.DestinationAccountId,
                Narration = request.Narration
            };

            var transferResponse = await _bankServiceProvider.Transfer(tranferRequest, transfer.ServerReference);

            if (!transferResponse.IsSuccessful)
            {
                transfer.TransferStatus = TransferStatus.Failed;
                transfer.ErrorCode = transferResponse.Error.ErrorCode;
                await _transferDAO.Update(transfer);

                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, transferResponse.Error.ErrorCode, _messageProvider.GetMessage(transferResponse.Error.ErrorCode));
            }

            transfer.TransferStatus = TransferStatus.Successful;
            await _transferDAO.Update(transfer);

            response.IsSuccessful = true;
            return response;
        }

        public async Task<BasicResponse> BeneficiaryTransfer(BeneficiaryTransferRequestDTO request, long userId)
        {
            BasicResponse response;

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var beneficiary = await _beneficiaryDAO.FindByReference(request.BeneficiaryReference);
            if (beneficiary == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            var transferRequest = new AuthenticatedTransferRequest
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountId,
                DestinationAccountId = beneficiary.AccountId,
                DestinationAccountName = beneficiary.AccountName,
                DestinationBankCode = beneficiary.BankCode,
                Narration = request.Narration,
                Pin = request.Pin,
                ClientReference = request.ClientReference
            };

            response = await Transfer(transferRequest, userId);

            return response;
        }

        public async Task<PayloadResponse<AccountResponseDTO>> GetAccountName(string accountNumber, string bankCode)
        {
            var response = new PayloadResponse<AccountResponseDTO>(false);

            if (string.IsNullOrEmpty(accountNumber) || string.IsNullOrEmpty(bankCode))
            {
                return ErrorResponse.Create<PayloadResponse<AccountResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Account Number and Bank code required.");
            }

            var result = await _bankServiceProvider.AccountEnquiry(accountNumber);
            if (!result.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<AccountResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE, result.Error.ErrorCode, _messageProvider.GetMessage(result.Error.ErrorCode));
            }

            var accountDetails = new AccountResponseDTO
            {
                Name = result.GetPayload().Name
            };

            response.IsSuccessful = true;
            response.SetPayload(accountDetails);

            return response;
        }

        private long GenerateServerReference()
        {
            return DateTime.Now.Ticks;
        }

        public async Task<PayloadResponse<IEnumerable<OtherBankDTO>>> GetBanks()
        {
            async Task<IEnumerable<OtherBankDTO>> func() => await _fipServiceProvider.GetBanks();

            var banks = await _cacheProvider.GetOrCreate("banklist", func);

            var response = new PayloadResponse<IEnumerable<OtherBankDTO>>(false);

            if (!banks.Any())
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<OtherBankDTO>>>(
                        FaultMode.INVALID_OBJECT_STATE, ResponseCodes.GENERAL_ERROR, _messageProvider.GetMessage(ResponseCodes.GENERAL_ERROR));
            }

            response.IsSuccessful = true;
            response.SetPayload(banks);

            return response;

        }


    }
}
