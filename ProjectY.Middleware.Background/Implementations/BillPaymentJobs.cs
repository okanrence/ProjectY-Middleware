using Microsoft.Extensions.Logging;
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
using static ProjectY.Middleware.Shared.ApplicationConstants;

namespace ProjectY.Middleware.Background.Implementations
{
    public class BillPaymentJobs : IBillPaymentJobs
    {
        private readonly IBillPaymentsProcessor _billPaymentsProcessor;
        private readonly IBillerRevisionDAO _billerRevisionDAO;
        private readonly ICacheDAO _cacheDAO;
        private readonly ILogger<BillPaymentJobs> _logger;
        private readonly IScheduledPaymentDAO _scheduledPaymentDAO;
        private readonly IJobDAO _jobDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IUserDAO _userDAO;
        private readonly IPaymentDAO _paymentDAO;

        public BillPaymentJobs(IBillPaymentsProcessor billPaymentsProcessor, IBillerRevisionDAO billerRevisionDAO,
            ICacheDAO cacheDAO, ILogger<BillPaymentJobs> logger, IScheduledPaymentDAO scheduledPaymentDAO,
            IJobDAO jobDAO, ICryptoProvider cryptoProvider, IUserDAO userDAO, IPaymentDAO paymentDAO)
        {
            _billPaymentsProcessor = billPaymentsProcessor;
            _billerRevisionDAO = billerRevisionDAO;
            _cacheDAO = cacheDAO;
            _logger = logger;
            _scheduledPaymentDAO = scheduledPaymentDAO;
            _jobDAO = jobDAO;
            _cryptoProvider = cryptoProvider;
            _userDAO = userDAO;
            _paymentDAO = paymentDAO;
        }
        public async Task RefreshBillersCache()
        {
            _logger.LogInformation("Started Refresh Biller Jobs");
            if (await ShouldUpdate())
            {
                await _cacheDAO.DeleteBillPaymentCache();
            }
        }

        public async Task ScheduledAirtimePayments()
        {
            var availableJobs = (await _jobDAO.GetScheduledTransferJobs()).ToList();
            _logger.LogInformation($"Available airtime jobs => {availableJobs.Count()}");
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
                var request = Util.DeserializeFromJson<AirtimeRequest>(scheduledPayment.PaymentDetails);

                var payment = new Payment
                {
                    UserId = user.Id,
                    SourceAccountNumber = request.SourceAccountNumber,
                    PaymentCode = request.PaymentCode,
                    Amount = request.Amount,
                    Narration = $"Airtime for {request.CustomerId}",
                    ClientReference = request.ClientReference,
                    PaymentStatus = PaymentStatus.Pending,
                    PaymentType = PaymentType.Airtime,
                    BeneficiaryCustomerId = request.CustomerId,
                    ServerReference = GenerateServerReference()
                };

                payment.Id = await _paymentDAO.Add(payment);

                var billPaymentDTO = new BillPaymentRequestDTO()
                {
                    Amount = request.Amount,
                    CustomerEmail = request.CustomerEmail,
                    CustomerId = request.CustomerId,
                    CustomerMobile = request.CustomerMobile,
                    PaymentCode = request.PaymentCode,
                    Reference = payment.ServerReference.ToString(),
                    SourceAccountNumber = request.SourceAccountNumber,
                    Narration = payment.Narration
                };

                var paymentResponse = await _billPaymentsProcessor.SendPaymentAdvice(billPaymentDTO);

                if (!paymentResponse.IsSuccessful)
                {
                    payment.PaymentStatus = PaymentStatus.Failed;
                    payment.ErrorCode = paymentResponse.Error.ErrorCode;
                    await _paymentDAO.Update(payment);

                }

                var servicePayload = paymentResponse.GetPayload();
                payment.PaymentStatus = (PaymentStatus)servicePayload.Status; //Danger!
                await _paymentDAO.Update(payment);

                DetermineJobState(job, scheduledPayment);

                var ticket = _jobDAO.Begin();
                _scheduledPaymentDAO.Join(ticket);

                await _jobDAO.Update(job);
                await _scheduledPaymentDAO.Update(scheduledPayment);
                ticket.Commit();

            }
        }

        private static void DetermineJobState(Job job, ScheduledPayment scheduledPayment)
        {
            switch (scheduledPayment.ScheduleFrequency)
            {
                case ScheduleFrequency.OneOff:
                    job.Status = JobStatus.Completed;
                    break;
                case ScheduleFrequency.Monthly:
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

                    break;
                case ScheduleFrequency.Weekly:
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

                    break;
            }
        }

        private long GenerateServerReference()
        {
            return DateTime.Now.Ticks;
        }

        public async Task ScheduledBillPayments()
        {
            var availableJobs = (await _jobDAO.GetScheduledTransferJobs()).ToList();
            _logger.LogInformation($"Available airtime jobs => {availableJobs.Count()}");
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
                var request = Util.DeserializeFromJson<BillPaymentRequest>(scheduledPayment.PaymentDetails);

                var payment = new Payment
                {
                    UserId = user.Id,
                    SourceAccountNumber = request.SourceAccountNumber,
                    BillerId = request.BillerId,
                    PaymentCode = request.PaymentCode,
                    Amount = request.Amount,
                    Narration = $"{request.BillerName}/{request.CustomerId}",
                    ClientReference = request.ClientReference,
                    PaymentStatus = PaymentStatus.Pending,
                    PaymentType = PaymentType.BillPayment,
                    ServerReference = GenerateServerReference(),
                    BeneficiaryCustomerId = request.CustomerId
                };

                payment.Id = await _paymentDAO.Add(payment);

                var billPaymentDTO = new BillPaymentRequestDTO()
                {
                    Amount = request.Amount,
                    CustomerEmail = request.CustomerEmail,
                    CustomerId = request.CustomerId,
                    CustomerMobile = request.CustomerMobile,
                    PaymentCode = request.PaymentCode,
                    Reference = payment.ServerReference.ToString(),
                    SourceAccountNumber = request.SourceAccountNumber,
                    Narration = payment.Narration
                };

                var paymentResponse = await _billPaymentsProcessor.SendPaymentAdvice(billPaymentDTO);

                if (!paymentResponse.IsSuccessful)
                {
                    payment.PaymentStatus = PaymentStatus.Failed;
                    payment.ErrorCode = paymentResponse.Error.ErrorCode;
                    await _paymentDAO.Update(payment);

                }

                var servicePayload = paymentResponse.GetPayload();
                payment.PaymentStatus = (PaymentStatus)servicePayload.Status; //Danger!
                await _paymentDAO.Update(payment);

                DetermineJobState(job, scheduledPayment);

                var ticket = _jobDAO.Begin();
                _scheduledPaymentDAO.Join(ticket);

                await _jobDAO.Update(job);
                await _scheduledPaymentDAO.Update(scheduledPayment);
                ticket.Commit();

            }
        }

        private async Task<bool> ShouldUpdate()
        {
            var shouldUpdate = false;
            var revisionResponse = await _billPaymentsProcessor.GetBillerRevision();
            var currentRevision = revisionResponse.GetPayload();
            var localRevision = await _billerRevisionDAO.GetRecent();
            if (!Equals(currentRevision, localRevision.Revision))
            {
                shouldUpdate = true;
                await _billerRevisionDAO.Add(new BillerRevision { Revision = currentRevision });
            };
            return shouldUpdate;
        }

    }
}
