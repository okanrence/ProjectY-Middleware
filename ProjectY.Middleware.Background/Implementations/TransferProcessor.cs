using Hangfire;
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
using System.Threading.Tasks;

namespace ProjectY.Middleware.Background.Implementations
{
    public class TransferProcessor : ITransferProcessor
    {
        private readonly IJobDAO _jobDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBankingServicesProcessor _bankProcessor;
        private readonly IUserDAO _userDAO;
        private readonly IFipProcessor _fipProcessor;
        private readonly ITransferDAO _transferDAO;
        private readonly SystemSettings _settings;

        public TransferProcessor(IJobDAO jobDAO, ICryptoProvider cryptoProvider, IBankingServicesProcessor bankProcessor, IUserDAO userDAO, IOptions<SystemSettings> settings, IFipProcessor fipProcessor, ITransferDAO transferDAO)
        {
            _jobDAO = jobDAO;
            _cryptoProvider = cryptoProvider;
            _bankProcessor = bankProcessor;
            _userDAO = userDAO;
            _fipProcessor = fipProcessor;
            _transferDAO = transferDAO;
            _settings = settings.Value;
        }
        public async Task MultipleTransfers()
        {
            try
            {
                var pendingJobs = await _jobDAO.GetPendingJobs(JobType.MultipleTransfer, JobStatus.Active);

                if (pendingJobs.Any())
                {
                    pendingJobs.ToList().ForEach(x => { x.Status = JobStatus.InProcess; x.DateUpdated = DateTime.Now; });

                    await _jobDAO.Update(pendingJobs);

                    foreach (var item in pendingJobs)
                    {
                        var isValidCheckSum = await _cryptoProvider.AreEqualAsync(item.Data, item.CheckSum, item.CheckSumSalt);
                        if (!isValidCheckSum)
                        {
                            continue;
                        }


                        var transfers = Util.DeserializeFromJson<IEnumerable<TransferRequestDTO>>(item.Data);

                        foreach (var transfer in transfers)
                        {
                            BackgroundJob.Enqueue(() => ProcessTransferAsync(transfer, item.UserId));
                        }
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }

        private string GenerateServerReference()
        {
            return DateTime.Now.Ticks.ToString();
        }

        private async Task<BasicResponse> ProcessTransferAsync(TransferRequestDTO request, long userId)
        {
            var user = await _userDAO.Find(userId);

            if (user == null)
            {
                return new BasicResponse(false);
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

            if (isIntraBank)
            {
                await ProcessLocalTransfer(request, transfer.ServerReference);
            }
            else
            {
                await ProcessExternalTransfer(request, user.Cif, transfer.ServerReference);
            }

            return new BasicResponse(true);

            async Task<BasicResponse> ProcessLocalTransfer(TransferRequestDTO request, string serveReference)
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


            async Task<BasicResponse> ProcessExternalTransfer(TransferRequestDTO request, string cif, string serverReference)
            {
                var sourceAccountDetailsResponse = await _bankProcessor.GetAccountAsync(request.SourceAccountId);

                if (!sourceAccountDetailsResponse.IsSuccessful)
                {
                    return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, sourceAccountDetailsResponse.Error.ErrorCode, sourceAccountDetailsResponse.Error.Description);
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

                var transferResponse = await _fipProcessor.TransferAsync(tranferRequest);
                return transferResponse;
            }

        }
        public Task ScheduledTransfers()
        {
            throw new NotImplementedException();
        }
    }
}
