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
using Org.BouncyCastle.Ocsp;
using NLog.Time;
using ProjectY.Middleware.Shared.Enums;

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
        private readonly IScheduledPaymentDAO _scheduledPaymentDAO;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;
        private readonly SystemSettings _settings;
        private const string FIRSTBANK = "First Bank Nigeria";
        private const string TransactionType = "Transfer";

        public TransferService(IMessageProvider messageProvider, IBankingServicesProcessor bankServiceProvider, ILogger<TransferService> logger,
                               ICryptoProvider cryptoProvider, IUserDAO userDAO, ITransferDAO transferDAO, IBeneficiaryDAO beneficiaryDAO,
                               IJobDAO jobDAO, IFipProcessor fipServiceProvider, IOptions<SystemSettings> options, ICacheProvider cacheProvider,
                               IScheduledPaymentDAO scheduledPaymentDAO, ICacheOptionsProvider cacheOptionsProvider
            )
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
            _scheduledPaymentDAO = scheduledPaymentDAO;
            _cacheOptionsProvider = cacheOptionsProvider;
            _settings = options.Value;
        }

        public async Task<PayloadResponse<TransferResponseDTO>> TransferAsync(AuthenticatedTransfer request, long userId)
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

            response = await DoTransferAsync(request, user, request.SaveBeneficiary);

            if (response.IsSuccessful && request.IsScheduled)
            {
                var scheduleInformation = request.ScheduleInformation;
                var schedule = new ScheduledPaymentRequestDTO()
                {
                    Iterations = scheduleInformation.Iterations,
                    OneTimePaymentDate = scheduleInformation.OneTimePaymentDate,
                    PaymentDescription = scheduleInformation.PaymentDescription,
                    PaymentFrequency = scheduleInformation.PaymentFrequency,
                    TransferDetails = (BaseTransferRequestDTO)request
                };

                BackgroundJob.Enqueue(() => CreateTransferSchedule(schedule, userId));
            }

            return response;

        }

        public async Task<PayloadResponse<TransferResponseDTO>> DoTransferAsync(BaseTransferRequestDTO request, User user, bool saveBeneficiary)
        {
            var response = new PayloadResponse<TransferResponseDTO>(false);

            var isIntraBank = request.DestinationBankCode == _settings.FbnBankCode;

            var transfer = new Transfer
            {
                UserId = user.Id,
                SourceAccountNumber = request.SourceAccountId,
                DestinationAccountNumber = request.DestinationAccountId,
                DestinationBankCode = request.DestinationBankCode,
                Amount = request.Amount,
                Narration = request.Narration,
                ClientReference = request.ClientReference,
                TransferStatus = TransferStatus.Started,
                TransferType = isIntraBank ? TransferType.IntraBankTransfer : TransferType.InterBankTransfer,
                ServerReference = Util.GenerateServerReference(),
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

                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(FaultMode.INVALID_OBJECT_STATE, transferResponse.Error.ErrorCode, transferResponse.Error.Description);
            }
            if (saveBeneficiary)
            {
                await SaveBeneficiary(request, user.Id);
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
                DestinationBank = isIntraBank ? FIRSTBANK : (await GetBanksAsync()).GetPayload()?.FirstOrDefault(x => x.BankCode == request.DestinationBankCode)?.BankName,
                TransferStatus = TransferResponseStatus.Successful.ToString(),
                TransactionType = TransactionType
            };
            response.SetPayload(payload);

            return response;

        }

        private async Task<BasicResponse> ValidatePin(string Pin, string userPin, string userPinSalt)
        {
            _logger.LogInformation($"{Pin}=>{userPin}=>{userPinSalt}");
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
                ServerReference = Util.GenerateServerReference(),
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
                DestinationBank = FIRSTBANK,
                TransactionType = TransactionType

            };
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<TransferResponseDTO>> BeneficiaryTransferAsync(BeneficiaryTransferRequestDTO request, long userId)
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

            var beneficiary = await _beneficiaryDAO.FindByReference(request.BeneficiaryReference);
            if (beneficiary == null)
            {
                return ErrorResponse.Create<PayloadResponse<TransferResponseDTO>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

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


            var transferRequest = new BaseTransferRequestDTO
            {
                Amount = request.Amount,
                SourceAccountId = request.SourceAccountNumber,
                DestinationAccountId = beneficiary.AccountId,
                DestinationAccountName = beneficiary.AccountName,
                DestinationBankCode = beneficiary.BankCode,
                Narration = request.Narration,
                ClientReference = request.ClientReference
            };

            return await DoTransferAsync(transferRequest, user, false);
        }

        public async Task<PayloadResponse<MultipleTransferResponse>> MultipleTransferAsync(MultipleTransferRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<MultipleTransferResponse>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<MultipleTransferResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<MultipleTransferResponse>>(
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

            var transferRequests = request.Transfers.Select(x => new MultipleTransferDTO()
            {
                Amount = x.Amount,
                ClientReference = x.ClientReference,
                Narration = x.Narration,
                DestinationAccountId = x.DestinationAccountId,
                DestinationAccountName = x.DestinationAccountName,
                DestinationBankCode = x.DestinationBankCode,
                SourceAccountId = x.SourceAccountId,
                SaveBeneficiary = x.SaveBeneficiary
            }).ToList();

            transferRequests.ForEach(x => BackgroundJob.Enqueue(() => MultipleTransferJobAsync(x, userId, user.Cif)));

            var payload = new MultipleTransferResponse { Message = "Transfers In Progress..." };
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task MultipleTransferJobAsync(MultipleTransferDTO request, long userId, string cif)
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
                    ServerReference = Util.GenerateServerReference()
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


        public async Task<PayloadResponse<IEnumerable<OtherBankDTO>>> GetBanksAsync()
        {
            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.Banks);
            var banks = await _cacheProvider.Get<IEnumerable<OtherBankDTO>>(cacheOptions.Identifier);

            if (banks == null)
            {
                banks = await _fipServiceProvider.GetBanksAsync();
                await _cacheProvider.Set(cacheOptions.Identifier, banks, cacheOptions);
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

        public async Task<PayloadResponse<TransferResponseDTO>> ScheduledTransferAsync(ScheduledPaymentRequestDTO request, long userId)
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

            await CreateTransferSchedule(request, userId);

            var payload = new TransferResponseDTO()
            {
                Amount = request.TransferDetails.Amount,
                DestinationAccountId = request.TransferDetails.DestinationAccountId,
                DestinationAccountName = request.TransferDetails.DestinationAccountName,
                Narration = request.TransferDetails.Narration,
                SourceAccountId = request.TransferDetails.SourceAccountId,
                TransferDate = request.OneTimePaymentDate.Value.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                DestinationBank = request.TransferDetails.DestinationBankCode == _settings.FbnBankCode ? FIRSTBANK : (await GetBanksAsync()).GetPayload()?.FirstOrDefault(x => x.BankCode == request.TransferDetails.DestinationBankCode)?.BankName,
                TransferStatus = TransferResponseStatus.Scheduled.ToString()
            };
            response = new PayloadResponse<TransferResponseDTO>(true);
            response.SetPayload(payload);

            return response;
        }

        public async Task CreateTransferSchedule(ScheduledPaymentRequestDTO request, long userId)
        {

            var transferData = Util.SerializeAsJson(request.TransferDetails);
            var salt = await _cryptoProvider.GenerateSaltAsync();
            var hashedData = await _cryptoProvider.GenerateHashAsync(new StringBuilder(transferData).Append($":{userId}").ToString(), salt);

            var scheduledPayments = new ScheduledPayment()
            {
                MaxIterations = request.Iterations.Value,
                CurrentIteration = 0,
                CheckSum = hashedData,
                CheckSumSalt = salt,
                IsActive = true,
                PaymentDetails = transferData,
                ScheduleFrequency = (ScheduleFrequency)request.PaymentFrequency,
                ScheduleType = ScheduleType.Transfer,
                StartDate = DateTime.Now,
                UserId = userId,
                Reference = Guid.NewGuid().ToString()
            };
            var ticket = _scheduledPaymentDAO.Begin();
            _jobDAO.Join(ticket);
            var scheduleId = await _scheduledPaymentDAO.Add(scheduledPayments);

            var job = new Job
            {
                UserId = userId,
                ScheduleId = scheduleId,
                JobType = JobType.ScheduledTransfer,
                Status = JobStatus.Active,
                NextExecutionDate = GetNextExecutionDate(request)
            };

            await _jobDAO.Add(job);

            ticket.Commit();
        }

        private DateTime GetNextExecutionDate(ScheduleBaseDTO request)
        {
            var today = DateTime.Now;
            DateTime nextExecutionDate = request.PaymentFrequency switch
            {
                PaymentFrequency.Weekly => today.AddDays(7),
                PaymentFrequency.Monthly => today.AddMonths(1),
                _ => request.OneTimePaymentDate.Value
            };

            return nextExecutionDate;
        }

        public async Task<PayloadResponse<IEnumerable<ScheduledPaymentsDTO>>> GetScheduledPaymentsAsync(long userId, ScheduleType? scheduleType = null)
        {
            var response = new PayloadResponse<IEnumerable<ScheduledPaymentsDTO>>();

            IEnumerable<ScheduledPayment> scheduledPayments;

            if (scheduleType != null)
            {
                scheduledPayments = await _scheduledPaymentDAO.GetUserSchedules(userId, scheduleType.Value);

            }
            else
            {
                scheduledPayments = await _scheduledPaymentDAO.GetUserSchedules(userId);
            }

            if (!scheduledPayments.Any())
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<ScheduledPaymentsDTO>>>(
                       FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                       ResponseCodes.REQUEST_NOT_FOUND,
                       _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));

            }

            var payload = scheduledPayments.Select(x => new ScheduledPaymentsDTO() { CurrentIteration = x.CurrentIteration, MaxIterations = x.MaxIterations, PaymentDetails = Util.DeserializeFromJson<BaseTransferRequestDTO>(x.PaymentDetails), Reference = x.Reference, ScheduleFrequency = x.ScheduleFrequency.ToString(), ScheduleType = x.ScheduleType.ToString(), StartDate = x.StartDate, DateCreated = x.DateCreated });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<BasicResponse> StopSchedule(string reference, long userId)
        {
            var response = new BasicResponse(false);

            var schedule = await _scheduledPaymentDAO.FindByReference(reference);

            if (schedule == null)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.REQUESTED_ENTITY_NOT_FOUND,
                        ResponseCodes.REQUEST_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
            }

            if (schedule.UserId != userId)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.REQUEST_MISMATCH,
                        _messageProvider.GetMessage(ResponseCodes.REQUEST_MISMATCH));
            }

            schedule.IsActive = false;
            schedule.DateLastUpdated = DateTime.Now;
            await _scheduledPaymentDAO.Update(schedule);

            response.IsSuccessful = true;

            return response;
        }

        public async Task<PayloadResponse<TransferChargesResponse>> GetApplicableChargeAsync(double amount)
        {
            var response = new PayloadResponse<TransferChargesResponse>(false);

            var charge = await _fipServiceProvider.GetApplicableChargesAsync(amount);
            var payload = new TransferChargesResponse() { Charge = Convert.ToDecimal(charge) };
            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }


        public async Task<PayloadResponse<IEnumerable<OtherBankDTO>>> Decode(string accountNumber)
        {
            var response = new PayloadResponse<IEnumerable<OtherBankDTO>>(false);

            if (string.IsNullOrEmpty(accountNumber) || accountNumber.Length != 10)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<OtherBankDTO>>>(
                      FaultMode.CLIENT_INVALID_ARGUMENT,
                      ResponseCodes.INVALID_INPUT_PARAMETER,
                      $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - AccountNumber");
            }

            var checkDigit = (int)char.GetNumericValue(accountNumber[9]);
            var banksResponse = await GetBanksAsync();
            if (!banksResponse.IsSuccessful)
            {
                return banksResponse;
            }
            var accountDigits = accountNumber.Select(a => (int)char.GetNumericValue(a)).ToArray();
            var payload = banksResponse.GetPayload().Where(a =>
            {
                var bankDigits = a.BankCode.Select(b => (int)char.GetNumericValue(b)).ToArray();
                var sum = 3 * bankDigits[0] + 7 * bankDigits[1] + 3 * bankDigits[2]
                                 + 3 * accountDigits[0] + 7 * accountDigits[1] + 3 * accountDigits[2]
                                  + 3 * accountDigits[3] + 7 * accountDigits[4] + 3 * accountDigits[5]
                                  + 3 * accountDigits[6] + 7 * accountDigits[7] + 3 * accountDigits[8];
                int result = 10 - sum % 10;
                if (result == 10)
                {
                    result = 0;
                }

                return result == checkDigit;
            }).Select(b => new OtherBankDTO
            {
                BankCode = b.BankCode,
                BankName = b.BankName
            });

            response.IsSuccessful = true;
            response.SetPayload(payload);

            return response;


        }
    }
}
