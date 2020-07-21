using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using static ProjectY.Middleware.Shared.ApplicationConstants;
using ProjectY.Middleware.Shared.Services;
using Hangfire;

namespace ProjectY.Middleware.Core.Implementations
{
    public class TransferService : ITransferService
    {
        private readonly IMessageProvider _messageProvider;
        private readonly IBankingServicesProcessor _bankProcessor;
        private readonly ILogger<TransferService> _logger;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IUserDAO _userDAO;
        private readonly ITransferDAO _transferDAO;
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly IJobDAO _jobDAO;
        private readonly IFipProcessor _fipServiceProvider;
        private readonly ICacheProvider _cacheProvider;
        private readonly SystemSettings _settings;
        private const string FIRSTBANK = "First Bank Nigeria";

        public TransferService(IMessageProvider messageProvider, IBankingServicesProcessor bankServiceProvider, ILogger<TransferService> logger,
                               ICryptoProvider cryptoProvider, IUserDAO userDAO, ITransferDAO transferDAO, IBeneficiaryDAO beneficiaryDAO,
                               IJobDAO jobDAO, IFipProcessor fipServiceProvider, IOptions<SystemSettings> options, ICacheProvider cacheProvider)
        {
            _messageProvider = messageProvider;
            _bankProcessor = bankServiceProvider;
            _logger = logger;
            _cryptoProvider = cryptoProvider;
            _userDAO = userDAO;
            _transferDAO = transferDAO;
            _beneficiaryDAO = beneficiaryDAO;
            _jobDAO = jobDAO;
            _fipServiceProvider = fipServiceProvider;
            _cacheProvider = cacheProvider;
            _settings = options.Value;
        }





        public async Task<PayloadResponse<TransferResponseDTO>> TransferAsync(AuthenticatedTransfer request, long userId)
        {
            var response = new PayloadResponse<TransferResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }
            var validatePin = await ValidatePin(request.Pin, user.Pin, user.PinSalt);

            if (!validatePin.IsSuccessful)
            {
                response.FaultType = validatePin.FaultType;
                response.Error = validatePin.Error;
                return response;
            }

            if (request.IsScheduled)
            {
                await CreateTransferSchedule(request);
                response.IsSuccessful = true;
                return response;
            }



            var isIntraBank = request.DestinationBankCode == _settings.FbnBankCode;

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
                TransferType = isIntraBank ? TransferType.IntraBankTransfer : TransferType.InterBankTransfer,
                ServerReference = GenerateServerReference(),
                TransferMode = TransferMode.Instant
            };

            transfer.Id = await _transferDAO.Add(transfer);

            BasicResponse transferResponse;

            if (isIntraBank)
            {
                transferResponse = await ProcessLocalTransfer(request, transfer.ServerReference);
            }
            else
            {
                transferResponse = await ProcessExternalTransfer(request, user.Cif, transfer.ServerReference);
            }

            if (!transferResponse.IsSuccessful)
            {
                transfer.TransferStatus = TransferStatus.Failed;
                transfer.ErrorCode = transferResponse.Error.ErrorCode;
                await _transferDAO.Update(transfer);

                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(FaultMode.INVALID_OBJECT_STATE, transferResponse.Error.ErrorCode, _messageProvider.GetMessage(transferResponse.Error.ErrorCode));
            }
            if (request.SaveBeneficiary)
            {
                await SaveBeneficiary(request, userId);
            }
            transfer.TransferStatus = TransferStatus.Successful;
            await _transferDAO.Update(transfer);

            response.IsSuccessful = true;

            var payload = new TransferResponseDTO()
            {
                Amount = request.Amount,
                DestinationAccountId = request.DestinationAccountId,
                DestinationAccountName = request.DestinationAccountName,
                Narration = request.Narration,
                SourceAccountId = request.SourceAccountId,
                TransferDate = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                DestinationBank = isIntraBank ? FIRSTBANK : (await GetBanksAsync()).GetPayload()?.FirstOrDefault(x => x.BankCode == request.DestinationBankCode)?.BankName
            };
            response.SetPayload(payload);

            return response;

            async Task CreateTransferSchedule(AuthenticatedTransfer request)
            {
                var transferData = Util.SerializeAsJson(request);
                var hashData = new StringBuilder(transferData).Append($":{userId}");

                var salt = await _cryptoProvider.GenerateSaltAsync();
                var hashedData = await _cryptoProvider.GenerateHashAsync(hashData.ToString(), salt);

                var job = new Job
                {
                    UserId = userId,
                    Data = transferData,
                    Frequency = request.PaymentFrequency,
                    JobType = JobType.ScheduledTransfer,
                    Status = JobStatus.Active,
                    PreferredDayOfTheWeek = request.DayOfTheWeek,
                    PreferredDayOfTheMonth = request.DayOfTheMonth,
                    NextExecutionDate = request.OneTimePaymentDate,
                    CheckSum = hashedData,
                    CheckSumSalt = salt
                };

                await _jobDAO.Add(job);
            }

            async Task<BasicResponse> ValidatePin(string Pin, string userPin, string userPinSalt)
            {
                var response = new BasicResponse(false);
                var verifyPin = await _cryptoProvider.AreEqualAsync(Pin, userPin, userPinSalt);
                if (!verifyPin)
                {
                    return ErrorResponse.Create<BasicResponse>(
                            FaultMode.UNAUTHORIZED,
                            ResponseCodes.INCORRECT_TRANSACTION_PIN,
                            _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

                }

                response.IsSuccessful = true;
                return response;
            }
        }

        public async Task<BasicResponse> ProcessLocalTransfer(BaseTransferRequestDTO request, string serveReference)
        {
            var tranferRequest = new LocalTransferDTO
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountId,
                DestinationAccountId = request.DestinationAccountId,
                Narration = request.Narration
            };
            var transferResponse = await _bankProcessor.TransferAsync(tranferRequest, serveReference);
            return transferResponse;
        }


        public async Task<BasicResponse> ProcessExternalTransfer(BaseTransferRequestDTO request, string cif, string serverReference)
        {
            var sourceAccountDetailsResponse = await _bankProcessor.GetAccountAsync(request.SourceAccountId);

            if (!sourceAccountDetailsResponse.IsSuccessful)
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, sourceAccountDetailsResponse.Error.ErrorCode, _messageProvider.GetMessage(sourceAccountDetailsResponse.Error.ErrorCode));
            }
            var sourceAccountDetails = sourceAccountDetailsResponse.GetPayload();
            var tranferRequest = new ExternalTransferDTO
            {
                Amount = request.Amount,
                SourceAccountNumber = request.SourceAccountId,
                SourceAccountCif = cif,
                SourceAccountName = sourceAccountDetails.Name,
                Reference = serverReference,
                SourceAccountSolId = sourceAccountDetails.SolId,
                BeneficiaryAccountNumber = request.DestinationAccountId,
                BeneficiaryBankCode = request.DestinationBankCode,
                BeneficiaryName = request.DestinationAccountName,
                Narration = request.Narration
            };

            var transferResponse = await _fipServiceProvider.TransferAsync(tranferRequest);
            return transferResponse;
        }



        private async Task SaveBeneficiary(BaseTransferRequestDTO request, long userId)
        {

            var beneficiary = new Beneficiary
            {
                UserId = userId,
                AccountId = request.DestinationAccountId,
                AccountName = request.DestinationAccountName,
                BankCode = request.DestinationBankCode,
                IsActive = true,
                Reference = Guid.NewGuid().ToString(),
                BeneficiaryType = BeneficiaryType.Transfers
            };

            await _beneficiaryDAO.Add(beneficiary);

        }

        public async Task<PayloadResponse<TransferResponseDTO>> SelfTransferAsync(SelfTransferDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");
            var response = new PayloadResponse<TransferResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var selfTransfer = new Transfer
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
                ServerReference = GenerateServerReference(),
                TransferMode = TransferMode.Instant
            };

            selfTransfer.Id = await _transferDAO.Add(selfTransfer);

            var tranferRequest = new LocalTransferDTO
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountId,
                DestinationAccountId = request.DestinationAccountId,
                Narration = request.Narration
            };

            var transferResponse = await _bankProcessor.TransferAsync(tranferRequest, selfTransfer.ServerReference);

            if (!transferResponse.IsSuccessful)
            {
                selfTransfer.TransferStatus = TransferStatus.Failed;
                selfTransfer.ErrorCode = transferResponse.Error.ErrorCode;
                await _transferDAO.Update(selfTransfer);

                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(FaultMode.INVALID_OBJECT_STATE, transferResponse.Error.ErrorCode, _messageProvider.GetMessage(transferResponse.Error.ErrorCode));
            }

            selfTransfer.TransferStatus = TransferStatus.Successful;
            await _transferDAO.Update(selfTransfer);

            var payload = new TransferResponseDTO()
            {
                Amount = request.Amount,
                DestinationAccountId = request.DestinationAccountId,
                DestinationAccountName = request.DestinationAccountName,
                Narration = request.Narration,
                SourceAccountId = request.SourceAccountId,
                TransferDate = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                DestinationBank = FIRSTBANK
            };
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<TransferResponseDTO>> BeneficiaryTransferAsync(BeneficiaryTransferRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var beneficiary = await _beneficiaryDAO.FindByReference(request.BeneficiaryReference);
            if (beneficiary == null)
            {
                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            var transferRequest = new AuthenticatedTransfer
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountNumber,
                DestinationAccountId = beneficiary.AccountId,
                DestinationAccountName = beneficiary.AccountName,
                DestinationBankCode = beneficiary.BankCode,
                Narration = request.Narration,
                Pin = request.Pin,
                ClientReference = request.ClientReference
            };

            return await TransferAsync(transferRequest, userId);
        }

        public async Task<PayloadResponse<MultipleTransferResponseDTO>> MultipleTransferAsync(MultipleTransferRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<MultipleTransferResponseDTO>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<MultipleTransferResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<MultipleTransferResponseDTO>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }
            var verifyPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);

            if (!verifyPin)
            {
                return ErrorResponse.Create<PayloadResponse<MultipleTransferResponseDTO>>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }

            var transferRequests = request.Transfers.Select(x => new MultipleTransferDTO() { Amount = x.Amount, ClientReference = x.ClientReference, Narration = x.Narration, DestinationAccountId = x.DestinationAccountId, DestinationAccountName = x.DestinationAccountName, DestinationBankCode = x.DestinationBankCode, SourceAccountId = x.SourceAccountId, SaveBeneficiary = x.SaveBeneficiary }).ToList();

            transferRequests.ForEach(x => BackgroundJob.Enqueue(() => MultipleTransferAsync(x, userId, user.Cif)));

            var payload = new MultipleTransferResponseDTO { Message = "Transfers In Progress..." };
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task MultipleTransferAsync(MultipleTransferDTO request, long userId, string cif)
        {
            try
            {
                var isIntraBank = request.DestinationBankCode == _settings.FbnBankCode;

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
                    TransferType = isIntraBank ? TransferType.IntraBankTransfer : TransferType.InterBankTransfer,
                    ServerReference = GenerateServerReference(),
                    TransferMode = TransferMode.Instant
                };
                transfer.Id = await _transferDAO.Add(transfer);

                BasicResponse transferResponse;
                if (isIntraBank)
                {
                    transferResponse = await ProcessLocalTransfer(request, transfer.ServerReference);
                }
                else
                {
                    transferResponse = await ProcessExternalTransfer(request, cif, transfer.ServerReference);
                }

                if (!transferResponse.IsSuccessful)
                {
                    transfer.TransferStatus = TransferStatus.Failed;
                    transfer.ErrorCode = transferResponse.Error.ErrorCode;
                    await _transferDAO.Update(transfer);
                    return;

                }

                transfer.TransferStatus = TransferStatus.Successful;
                await _transferDAO.Update(transfer);

                if (request.SaveBeneficiary)
                {
                    await SaveBeneficiary(request, userId);
                }
            }
            catch (Exception e)
            {
                _logger.LogError("Error At MultipleTransferAsync", e);
            }
        }
        public async Task<PayloadResponse<NameEnquiryResponseDTO>> GetAccountNameAsync(string accountNumber, string bankCode)
        {
            if (string.IsNullOrEmpty(accountNumber) || string.IsNullOrEmpty(bankCode))
            {
                return ErrorResponse.Create<PayloadResponse<NameEnquiryResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Account Number and Bank code required.");
            }

            PayloadResponse<NameEnquiryResponseDTO> result;

            if (bankCode.Equals(_settings.FbnBankCode))
            {
                result = await _bankProcessor.AccountEnquiryAsync(accountNumber);
            }
            else
            {
                result = await _fipServiceProvider.NameEnquiryAsync(accountNumber, bankCode);
            }

            return result;
        }

        private string GenerateServerReference()
        {
            return DateTime.Now.Ticks.ToString();
        }

        public async Task<PayloadResponse<IEnumerable<OtherBankDTO>>> GetBanksAsync()
        {
            var banks = await _cacheProvider.Get<IEnumerable<OtherBankDTO>>(CacheKeys.OTHERBANKS);

            if (banks == null)
            {
                banks = await _fipServiceProvider.GetBanksAsync();
                await _cacheProvider.Set(CacheKeys.OTHERBANKS, banks);
            }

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
