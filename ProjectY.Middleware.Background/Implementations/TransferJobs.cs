using Hangfire;
using Hangfire.States;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Math.EC.Rfc7748;
using Org.BouncyCastle.Ocsp;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background.Implementations
{
    public class TransferJobs : ITransferJobs
    {
        private readonly IJobDAO _jobDAO;
        private readonly ILogger<TransferJobs> _logger;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBankingServicesProcessor _bankProcessor;
        private readonly IUserDAO _userDAO;
        private readonly IFipProcessor _fipProcessor;
        private readonly ITransferDAO _transferDAO;
        private readonly IScheduledPaymentDAO _scheduledPaymentDAO;
        private readonly IBeneficiaryDAO _beneficiaryDAO;
        private readonly SystemSettings _settings;

        public TransferJobs(IJobDAO jobDAO, ILogger<TransferJobs> logger, ICryptoProvider cryptoProvider, IBankingServicesProcessor bankProcessor, IUserDAO userDAO, IOptions<SystemSettings> settings, IFipProcessor fipProcessor, ITransferDAO transferDAO, IScheduledPaymentDAO scheduledPaymentDAO, IBeneficiaryDAO beneficiaryDAO)
        {
            _jobDAO = jobDAO;
            _logger = logger;
            _cryptoProvider = cryptoProvider;
            _bankProcessor = bankProcessor;
            _userDAO = userDAO;
            _fipProcessor = fipProcessor;
            _transferDAO = transferDAO;
            _scheduledPaymentDAO = scheduledPaymentDAO;
            _beneficiaryDAO = beneficiaryDAO;
            _settings = settings.Value;
        }

        public async Task<BasicResponse> DoTransferAsync(BaseTransferRequestDTO request, User user)
        {
            var response = new BasicResponse(false);
            string transferReference = string.Empty;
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
              var  interBankResponse = await ProcessExternalTransfer(request, user.Cif, transfer.ServerReference);
                transferReference = interBankResponse.IsSuccessful ? interBankResponse.GetPayload() : string.Empty;
                transferResponse = (BasicResponse)interBankResponse;
            }

            if (!transferResponse.IsSuccessful)
            {
                transfer.TransferStatus = TransferStatus.Failed;
                transfer.ErrorCode = transferResponse.Error.ErrorCode;
                await _transferDAO.Update(transfer);
                return transferResponse;
            }

            transfer.TransferStatus = TransferStatus.Successful;
            //transfer.TransferReference = transferReference;
            await _transferDAO.Update(transfer);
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


        public async Task<PayloadResponse<string>> ProcessExternalTransfer(BaseTransferRequestDTO request, string cif, string serverReference)
        {
            var response = new PayloadResponse<string>(false);
            var sourceAccountDetailsResponse = await _bankProcessor.GetAccountAsync(request.SourceAccountId);

            if (!sourceAccountDetailsResponse.IsSuccessful)
            {
                response.Error = new ErrorResponse() { ErrorCode = sourceAccountDetailsResponse.Error.ErrorCode };

                return response;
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

            return  await _fipProcessor.TransferAsync(tranferRequest);
        }

        public async Task ScheduledTransfers()
        {
            var availableJobs = (await _jobDAO.GetScheduledTransferJobs()).ToList();
            _logger.LogInformation($"available jobs => {availableJobs.Count()}");
            if (!availableJobs.Any())
            {
                return;

            }
            availableJobs.ForEach(x => { x.DateUpdated = DateTime.Now; x.Status = JobStatus.InProcess; });
            await _jobDAO.Update(availableJobs);

            foreach (var job in availableJobs)
            {
                var scheduledPayment = job.scheduledPayment;
                var hashData = new StringBuilder(scheduledPayment.PaymentDetails).Append($":{scheduledPayment.UserId}").ToString();
                var isValidCheckSum = await _cryptoProvider.AreEqualAsync(hashData, scheduledPayment.CheckSum, scheduledPayment.CheckSumSalt);
                if (!isValidCheckSum)
                {
                    _logger.LogCritical($"Data integrity check failed : Schedule Payment => {scheduledPayment.Id}");
                    continue; 
                }

                var user = await _userDAO.Find(scheduledPayment.UserId);
                var paymentDetails = Util.DeserializeFromJson<BaseTransferRequestDTO>(scheduledPayment.PaymentDetails);

                var transferResponse = await DoTransferAsync(paymentDetails, user);
                job.DateUpdated = DateTime.Now;

                if (scheduledPayment.ScheduleFrequency == ScheduleFrequency.OneOff)
                {
                    job.Status = JobStatus.Completed;
                }
                else if (scheduledPayment.ScheduleFrequency == ScheduleFrequency.Monthly)
                {
                    scheduledPayment.CurrentIteration++;
                    if (scheduledPayment.CurrentIteration == scheduledPayment.MaxIterations)
                    {
                        job.Status = JobStatus.Completed;
                    }
                    else
                    {
                        job.NextExecutionDate = job.NextExecutionDate.Value.AddMonths(1);
                        job.Status = JobStatus.Active;
                    }
                }
                else if (scheduledPayment.ScheduleFrequency == ScheduleFrequency.Weekly)
                {
                    scheduledPayment.CurrentIteration++;
                    if (scheduledPayment.CurrentIteration == scheduledPayment.MaxIterations)
                    {
                        job.Status = JobStatus.Completed;
                    }
                    else
                    {
                        job.NextExecutionDate = job.NextExecutionDate.Value.AddDays(7);
                        job.Status = JobStatus.Active;
                    }
                }

                var ticket = _jobDAO.Begin();
                _scheduledPaymentDAO.Join(ticket);

                await _jobDAO.Update(job);
                await _scheduledPaymentDAO.Update(scheduledPayment);
                ticket.Commit();
            }
        }
    }
}
