using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Ocsp;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Processors;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;
using static ProjectY.Middleware.Shared.ApplicationConstants;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Shared.Enums;
using ProjectY.Middleware.Shared.BackgroundWorker;

namespace ProjectY.Middleware.Core.Implementations
{
    public class BillPaymentServices : IBillPaymentService
    {
        private readonly IBillPaymentsProcessor _billPaymentsProcessor;
        private readonly IBillerCategoryDAO _billerCategoryDAO;
        private readonly IBeneficiaryDAO _paymentBeneficiaryDAO;
        private readonly ICacheProvider _cacheProvider;
        private readonly IBillerProductDAO _billerProductDAO;
        private readonly IBillerDAO _billerDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IBillerRevisionDAO _billerRevisionDAO;
        private readonly IAirtimeBillerDAO _airtimeBillerDAO;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;
        private readonly IJobDAO _jobDAO;
        private readonly IBackgroundTaskQueue _backgroundTaskQueue;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<BillPaymentServices> _logger;
        private readonly IUserDAO _userDAO;
        private readonly IPaymentDAO _paymentDAO;
        private readonly IScheduledPaymentDAO _scheduledPaymentDAO;

        private const string AirtimeTransactionType = "Airtime";
        private const string BillsTransactionType = "Bills Payment";
        public BillPaymentServices(IBillPaymentsProcessor billPaymentsProcessor, IBillerCategoryDAO billerCategoryDAO, IBeneficiaryDAO paymentBeneficiaryDAO, ICacheProvider cacheProvider,
            IBillerProductDAO billerProductDAO, IBillerDAO billerDAO, IOptions<SystemSettings> settingsProvider, ICryptoProvider cryptoProvider, IBillerRevisionDAO billerRevisionDAO,
            IAirtimeBillerDAO airtimeBillerDAO, ICacheOptionsProvider cacheOptionsProvider, IJobDAO jobDAO,
          IMessageProvider messageProvider, ILogger<BillPaymentServices> logger, IUserDAO userDAO, IPaymentDAO paymentDAO, IScheduledPaymentDAO scheduledPaymentDAO, IBackgroundTaskQueue backgroundTaskQueue)
        {
            _billPaymentsProcessor = billPaymentsProcessor;
            _billerCategoryDAO = billerCategoryDAO;
            _paymentBeneficiaryDAO = paymentBeneficiaryDAO;
            _cacheProvider = cacheProvider;
            _billerProductDAO = billerProductDAO;
            _billerDAO = billerDAO;
            _cryptoProvider = cryptoProvider;
            _billerRevisionDAO = billerRevisionDAO;
            _airtimeBillerDAO = airtimeBillerDAO;
            _cacheOptionsProvider = cacheOptionsProvider;
            _jobDAO = jobDAO;
            _backgroundTaskQueue = backgroundTaskQueue;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _logger = logger;
            _userDAO = userDAO;
            _paymentDAO = paymentDAO;
            _scheduledPaymentDAO = scheduledPaymentDAO;
        }
        public async Task<PayloadResponse<IEnumerable<AirtimeBillerResponse>>> GetAirtimeBillersAsync()
        {
            var response = new PayloadResponse<IEnumerable<AirtimeBillerResponse>>();
            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.AirtimeBillers);
            var cachedBillers = await _cacheProvider.Get<IEnumerable<AirtimeBillerResponse>>(cacheOptions.Identifier);

            if (cachedBillers != null)
            {
                response.IsSuccessful = true;
                response.SetPayload(cachedBillers);

                return response;
            }

            var localBillers = await _airtimeBillerDAO.GetAll();

            if (!localBillers.Any())
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<AirtimeBillerResponse>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
            }

            var payload = localBillers.Select(x => new AirtimeBillerResponse() { Name = x.Name, PaymentCode = x.PaymentCode }).ToList();
            await _cacheProvider.Set(cacheOptions.Identifier, payload, cacheOptions);


            response.IsSuccessful = true;
            response.SetPayload(payload);

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<CategoryDTO>>> GetBillerCategoriesAsync()
        {
            var response = new PayloadResponse<IEnumerable<CategoryDTO>>();
            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.Categories);

            var cachedCategories = await _cacheProvider.Get<IEnumerable<CategoryDTO>>(cacheOptions.Identifier);

            if (cachedCategories != null)
            {
                response.IsSuccessful = true;
                response.SetPayload(cachedCategories);
                return response;
            }

            //var localCategories = await _billerCategoryDAO.GetAll();

            //if (localCategories.Any())
            //{
            //    var payload = localCategories.Select(x => new CategoryDTO() { Id = x.BillerCategoryId, Description = x.Description, Name = x.Name }).ToList();

            //    await _cacheProvider.Set(CacheKeys.CATEGORIES, payload);

            //    response.IsSuccessful = true;
            //    response.SetPayload(payload);
            //    return response;
            //}

            var serviceResponse = await _billPaymentsProcessor.GetBillerCategories();
            if (!serviceResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<CategoryDTO>>>(FaultMode.INVALID_OBJECT_STATE, serviceResponse.Error.ErrorCode, _messageProvider.GetMessage(serviceResponse.Error.ErrorCode));

            }

            var newCache = serviceResponse.GetPayload();
            await _cacheProvider.Set(cacheOptions.Identifier, newCache.ToList(), cacheOptions);

            return serviceResponse;
        }

        public async Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetBillerProductsAsync(string billerId)
        {

            var response = new PayloadResponse<IEnumerable<BillerProductDTO>>();
            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.BillerProducts);

            var cacheKey = $"{cacheOptions.Identifier}-{billerId}";

            var cachedProducts = (await _cacheProvider.Get<IEnumerable<BillerProductDTO>>(cacheKey));

            if (cachedProducts != null)
            {
                response.SetPayload(cachedProducts);
                response.IsSuccessful = true;
                return response;
            }

            response = await _billPaymentsProcessor.GetPaymentItems(billerId);
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerProductDTO>>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }
            await _cacheProvider.Set(cacheKey, response.GetPayload().ToList(), cacheOptions);

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillersAsync(string categoryId)
        {
            var response = new PayloadResponse<IEnumerable<BillerDTO>>();
            var categoryBillers = new List<BillerDTO>();

            var cacheOptions = _cacheOptionsProvider.GetOptions(Shared.DistributedCache.CacheEnum.Billers);

            var cachedBillers = (await _cacheProvider.Get<IEnumerable<BillerCategoryDTO>>(cacheOptions.Identifier))?.FirstOrDefault(x => x.Id.Equals(categoryId))?.Billers.ToList();

            if (cachedBillers != null)
            {
                response.SetPayload(cachedBillers);
                response.IsSuccessful = true;
                return response;
            }

            _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await CacheAllBillers(cacheOptions));

            var newBillersResponse = await _billPaymentsProcessor.GetBillers(categoryId);

            if (!newBillersResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerDTO>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, newBillersResponse.Error.ErrorCode, _messageProvider.GetMessage(newBillersResponse.Error.ErrorCode));
            }

            //Not sure we really need this.
            //var localBillers = await _billerDAO.FindByCategory(categoryId);

            //if (!localBillers.Any())
            //{
            //    var newBillersResponse = await _billPaymentsProcessor.GetBillers(categoryId);

            //    if (!newBillersResponse.IsSuccessful)
            //    {
            //        return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerDTO>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, newBillersResponse.Error.ErrorCode, _messageProvider.GetMessage(newBillersResponse.Error.ErrorCode));
            //    }


            //    var newBillers = newBillersResponse.GetPayload()?.FirstOrDefault().Billers;
            //    response.SetPayload(newBillers);
            //    response.IsSuccessful = true;
            //    return response;
            //}

            //var payload = localBillers.Select(x => new BillerDTO() { Id = x.BillerId, CurrencySymbol = x.CurrencySymbol, CustomerField1 = x.CustomerField1, CustomerField2 = x.CustomerField2, CustomSectionUrl = x.CustomSectionUrl, LogoUrl = x.LogoUrl, Narration = x.Narration, CurrencyCode = x.CurrencyCode, Name = x.Name, ShortName = x.ShortName, SupportEmail = x.SupportEmail, Surcharge = x.Surcharge }).ToList();
            var payload = newBillersResponse.GetPayload()?.FirstOrDefault().Billers;
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task CacheAllBillers(CacheOptions options)
        {
            var newBillers = await _billPaymentsProcessor.GetBillers();
            if (newBillers.IsSuccessful)
            {
                var payload = newBillers.GetPayload()?.ToList();
                _logger.LogInformation($"payload => {payload}");
                await _cacheProvider.Set(options.Identifier, payload, options);
            }
        }

        public Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetRecentBillerProductsAsync(string billerId, long userId)
        {
            throw new NotImplementedException();
        }

        public async Task<PayloadResponse<BillPaymentResponse>> PayBillAsync(AuthenticatedBillPayment request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<BillPaymentResponse>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);
            request.Amount /= 100;

            var payment = new Payment
            {
                UserId = userId,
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

            if (string.IsNullOrEmpty(user.Pin))
            {
                payment.PaymentStatus = PaymentStatus.Failed;
                payment.ErrorCode = ResponseCodes.NO_PIN;
                await _paymentDAO.Update(payment);

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));
            }

            var isValidPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);
            if (isValidPin)
            {
                payment.PaymentStatus = PaymentStatus.Failed;
                payment.ErrorCode = ResponseCodes.INCORRECT_TRANSACTION_PIN;
                await _paymentDAO.Update(payment);

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }


            var billPaymentDTO = new BillPaymentRequestDTO()
            {
                Amount = request.Amount,
                CustomerEmail = user.EmailAddress,
                CustomerId = request.CustomerId,
                CustomerMobile = user.PhoneNumber,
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

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(FaultMode.INVALID_OBJECT_STATE, paymentResponse.Error.ErrorCode, _messageProvider.GetMessage(paymentResponse.Error.ErrorCode));
            }

            if (request.SaveBeneficiary)
            {
                _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await SaveBillBeneficiary(request, userId));
            }

            if (request.IsScheduled)
            {
                var scheduleInformation = request.ScheduleInformation;
                var schedule = new ScheduledBillPaymentDTO()
                {
                    Iterations = scheduleInformation.Iterations,
                    OneTimePaymentDate = scheduleInformation.OneTimePaymentDate,
                    PaymentDescription = scheduleInformation.PaymentDescription,
                    PaymentFrequency = scheduleInformation.PaymentFrequency,
                    PaymentDetails = request
                };

                _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await CreateBillPaymentSchedule(schedule, userId));
            }

            var servicePayload = paymentResponse.GetPayload();
            payment.PaymentStatus = (PaymentStatus)servicePayload.Status; //Danger!
            await _paymentDAO.Update(payment);

            var payload = new BillPaymentResponse()
            {
                Amount = request.Amount,
                CustomerEmail = request.CustomerEmail,
                CustomerId = request.CustomerId,
                CustomerMobile = request.CustomerMobile,
                PaymentDate = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                Status = TransferResponseStatus.Successful.ToString(),
                SourceAccountNumber = request.SourceAccountNumber,
                TransactionType = BillsTransactionType
            };


            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        private async Task SaveBillBeneficiary(AuthenticatedBillPayment request, long userId)
        {
            var beneficiary = new Beneficiary
            {
                UserId = userId,
                AccountId = request.CustomerId,
                BillerId = request.BillerId,
                BillerName = request.BillerName,
                ProductCode = request.PaymentCode,
                ProductName = request.ProductName,
                IsActive = true,
                Reference = Guid.NewGuid().ToString(),
                BeneficiaryType = BeneficiaryType.BillPayments
            };

            await _paymentBeneficiaryDAO.Add(beneficiary).ConfigureAwait(false);
        }

        private long GenerateServerReference()
        {
            return DateTime.Now.Ticks;
        }

        public async Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomerAsync(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                return ErrorResponse.Create<PayloadResponse<CustomerValidationDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Customer Id");
            }

            var response = await _billPaymentsProcessor.ValidateCustomer(customerId);
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<CustomerValidationDTO>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }

            return response;
        }

        public async Task<PayloadResponse<BillPaymentResponse>> PayBeneficiaryAsync(BeneficiaryBillPayment request, long userId)
        {

            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var beneficiary = await _paymentBeneficiaryDAO.FindByReference(request.BenefciaryReference);

            if (beneficiary == null)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.BENEFICIARY_NOT_FOUND,
                        _messageProvider.GetMessage(ResponseCodes.BENEFICIARY_NOT_FOUND));
            }

            var payment = new AuthenticatedBillPayment
            {
                Amount = request.Amount,
                BillerId = beneficiary.BillerId,
                BillerName = beneficiary.BillerName,
                ClientReference = request.ClientReference,
                CustomerEmail = beneficiary.Email,
                CustomerId = beneficiary.AccountId,
                CustomerMobile = beneficiary.PhoneNumber,
                PaymentCode = beneficiary.ProductCode,
                ProductName = beneficiary.ProductName,
                SourceAccountNumber = request.SourceAccountNumber,
                Pin = request.Pin
            };

            return await PayBillAsync(payment, userId);

        }


        public async Task<PayloadResponse<BillPaymentResponse>> BuyAirtimeAsync(AuthenticatedAirtimeRequest request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<BillPaymentResponse>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            var payment = new Payment
            {
                UserId = userId,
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

            if (string.IsNullOrEmpty(user.Pin))
            {
                payment.PaymentStatus = PaymentStatus.Failed;
                payment.ErrorCode = ResponseCodes.NO_PIN;
                await _paymentDAO.Update(payment);

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));
            }

            var isValidPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);
            if (isValidPin)
            {
                payment.PaymentStatus = PaymentStatus.Failed;
                payment.ErrorCode = ResponseCodes.INCORRECT_TRANSACTION_PIN;
                await _paymentDAO.Update(payment);

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }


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

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(FaultMode.INVALID_OBJECT_STATE, paymentResponse.Error.ErrorCode, _messageProvider.GetMessage(paymentResponse.Error.ErrorCode));
            }

            if (request.SaveBeneficiary)
            {
                _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await SaveAirtimeBeneficiary(request, userId));
            }

            if (request.IsScheduled)
            {
                var scheduleInformation = request.ScheduleInformation;
                var schedule = new ScheduledAirtimeRequestDTO()
                {
                    Iterations = scheduleInformation.Iterations,
                    OneTimePaymentDate = scheduleInformation.OneTimePaymentDate,
                    PaymentDescription = scheduleInformation.PaymentDescription,
                    PaymentFrequency = scheduleInformation.PaymentFrequency,
                    PaymentDetails = request
                };

                _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await CreateAirtimeSchedule(schedule, userId));
            }


            var serviceResponse = paymentResponse.GetPayload();
            payment.PaymentStatus = (PaymentStatus)serviceResponse.Status; //Danger!
            await _paymentDAO.Update(payment);

            var payload = new BillPaymentResponse()
            {
                Amount = request.Amount,
                CustomerEmail = request.CustomerEmail,
                CustomerId = request.CustomerId,
                CustomerMobile = request.CustomerMobile,
                PaymentDate = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                Status = TransferResponseStatus.Successful.ToString(),
                SourceAccountNumber = request.SourceAccountNumber,
                TransactionType = AirtimeTransactionType
            };

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        private async Task SaveAirtimeBeneficiary(AirtimeRequest request, long userId)
        {
            var beneficiary = new Beneficiary
            {
                UserId = userId,
                AccountId = request.CustomerId,
                ProductCode = request.PaymentCode,
                IsActive = true,
                Reference = Guid.NewGuid().ToString(),
                BeneficiaryType = BeneficiaryType.BillPayments
            };
            await _paymentBeneficiaryDAO.Add(beneficiary).ConfigureAwait(false);
        }

        public async Task<PayloadResponse<BillPaymentResponse>> BuySelfAirtimeAsync(AirtimeRequest request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<BillPaymentResponse>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            var payment = new Payment
            {
                UserId = userId,
                SourceAccountNumber = request.SourceAccountNumber,
                PaymentCode = request.PaymentCode,
                Amount = request.Amount,
                Narration = $"Airtime for {request.CustomerId}",
                ClientReference = request.ClientReference,
                PaymentStatus = PaymentStatus.Pending,
                PaymentType = PaymentType.BillPayment,
                BeneficiaryCustomerId = user.PhoneNumber,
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
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(FaultMode.INVALID_OBJECT_STATE, paymentResponse.Error.ErrorCode, _messageProvider.GetMessage(paymentResponse.Error.ErrorCode));
            }


            var servicePayload = paymentResponse.GetPayload();
            payment.PaymentStatus = (PaymentStatus)servicePayload.Status; //Danger!
            await _paymentDAO.Update(payment);

            var payload = new BillPaymentResponse()
            {
                Amount = request.Amount,
                CustomerEmail = request.CustomerEmail,
                CustomerId = request.CustomerId,
                CustomerMobile = request.CustomerMobile,
                PaymentDate = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                Status = TransferResponseStatus.Successful.ToString(),
                SourceAccountNumber = request.SourceAccountNumber,
            };

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<BillPaymentResponse>> ScheduledAirtimeAsync(ScheduledAirtimeRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }

            var isValidPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);
            if (isValidPin)
            {

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }

            await CreateAirtimeSchedule(request, userId);

            var payload = new BillPaymentResponse()
            {
                Amount = request.PaymentDetails.Amount,
                CustomerEmail = request.PaymentDetails.CustomerEmail,
                CustomerId = request.PaymentDetails.CustomerId,
                CustomerMobile = request.PaymentDetails.CustomerMobile,
                PaymentDate = request.OneTimePaymentDate?.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                Status = TransferResponseStatus.Scheduled.ToString(),
                SourceAccountNumber = request.PaymentDetails.SourceAccountNumber,
            };
            var response = new PayloadResponse<BillPaymentResponse>(true);
            response.SetPayload(payload);

            return response;
        }

        public async Task<PayloadResponse<BillPaymentResponse>> ScheduledBillPaymentAsync(ScheduledBillPaymentDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }

            var isValidPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);
            if (isValidPin)
            {

                return ErrorResponse.Create<PayloadResponse<BillPaymentResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }

            await CreateBillPaymentSchedule(request, userId);

            var payload = new BillPaymentResponse()
            {
                Amount = request.PaymentDetails.Amount,
                BillerName = request.PaymentDetails.BillerName,
                CustomerEmail = request.PaymentDetails.CustomerEmail,
                CustomerId = request.PaymentDetails.CustomerId,
                CustomerMobile = request.PaymentDetails.CustomerMobile,
                PaymentDate = request.OneTimePaymentDate?.ToString("dd-MMM-yyyy hh:mm:ss tt"),
                ProductName = request.PaymentDetails.ProductName,
                Status = TransferResponseStatus.Scheduled.ToString(),
                SourceAccountNumber = request.PaymentDetails.SourceAccountNumber,
            };
            var response = new PayloadResponse<BillPaymentResponse>(true);
            response.SetPayload(payload);

            return response;
        }


        public async Task CreateAirtimeSchedule(ScheduledAirtimeRequestDTO request, long userId)
        {

            var transferData = Util.SerializeAsJson(request.PaymentDetails);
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
                ScheduleType = ScheduleType.Airtime,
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
        public async Task CreateBillPaymentSchedule(ScheduledBillPaymentDTO request, long userId)
        {

            var transferData = Util.SerializeAsJson(request.PaymentDetails);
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
                ScheduleType = ScheduleType.BillPayment,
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

        public async Task<PayloadResponse<MultipleAirtimeResponse>> MultipleAirtimeAsync(MultipleAirtimeRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<MultipleAirtimeResponse>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<MultipleAirtimeResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<MultipleAirtimeResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<MultipleAirtimeResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }

            var isValidPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);
            if (isValidPin)
            {

                return ErrorResponse.Create<PayloadResponse<MultipleAirtimeResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }

            var airtimeRequests = request.Transactions.Select(x => new MultipleAirtimeDTO()
            {
                Amount = x.Amount,
                ClientReference = x.ClientReference,
                CustomerEmail = x.CustomerEmail,
                CustomerId = x.CustomerId,
                CustomerMobile = x.CustomerMobile,
                PaymentCode = x.PaymentCode,
                SourceAccountNumber = x.SourceAccountNumber,
                SaveBeneficiary = x.SaveBeneficiary
            }).ToList();

            airtimeRequests.ForEach(x => _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await MultipleAirtimeJobAsync(x, userId)));

            var payload = new MultipleAirtimeResponse { Message = "Payment In Progress..." };
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }

        public async Task MultipleAirtimeJobAsync(MultipleAirtimeDTO request, long userId)
        {
            try
            {
                var payment = new Payment
                {
                    UserId = userId,
                    SourceAccountNumber = request.SourceAccountNumber,
                    PaymentCode = request.PaymentCode,
                    Amount = request.Amount,
                    Narration = $"Airtime for {request.CustomerId}",
                    ClientReference = request.ClientReference,
                    PaymentStatus = PaymentStatus.Pending,
                    PaymentType = PaymentType.BillPayment,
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
                    return;
                }

                payment.PaymentStatus = PaymentStatus.Paid;
                payment.ErrorCode = paymentResponse.Error.ErrorCode;
                await _paymentDAO.Update(payment);

                if (request.SaveBeneficiary)
                {
                    await SaveAirtimeBeneficiary(request, userId).ConfigureAwait(false);
                }
            }
            catch (Exception e)
            {
                _logger.LogError("Error At MultipleTransferAsync", e);
            }
        }

        public async Task<PayloadResponse<MultipleBillPaymentResponse>> MultipleBillPaymentAsync(MultipleBillPaymentRequestDTO request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<MultipleBillPaymentResponse>(false);

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<PayloadResponse<MultipleBillPaymentResponse>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<MultipleBillPaymentResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<PayloadResponse<MultipleBillPaymentResponse>>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));

            }

            var isValidPin = await _cryptoProvider.AreEqualAsync(request.Pin, user.Pin, user.PinSalt);
            if (isValidPin)
            {

                return ErrorResponse.Create<PayloadResponse<MultipleBillPaymentResponse>>(
                        FaultMode.INVALID_OBJECT_STATE,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));

            }

            var airtimeRequests = request.Transactions.Select(x => new MultipleBillPaymentDTO()
            {
                Amount = x.Amount,
                ClientReference = x.ClientReference,
                CustomerEmail = x.CustomerEmail,
                CustomerId = x.CustomerId,
                CustomerMobile = x.CustomerMobile,
                PaymentCode = x.PaymentCode,
                SourceAccountNumber = x.SourceAccountNumber,
                SaveBeneficiary = x.SaveBeneficiary,
                BillerId = x.BillerId,
                BillerName = x.BillerName,
                ProductName = x.ProductName
            }).ToList();

            airtimeRequests.ForEach(x => _backgroundTaskQueue.QueueBackgroundWorkItem(async token => await MultipleBillPaymentJobAsync(x, userId)));

            var payload = new MultipleBillPaymentResponse { Message = "Payments In Progress..." };
            response.SetPayload(payload);
            response.IsSuccessful = true;
            return response;
        }


        public async Task MultipleBillPaymentJobAsync(MultipleBillPaymentDTO request, long userId)
        {
            try
            {
                var payment = new Payment
                {
                    UserId = userId,
                    SourceAccountNumber = request.SourceAccountNumber,
                    PaymentCode = request.PaymentCode,
                    Amount = request.Amount,
                    Narration = $"{request.BillerName}/{request.CustomerId}",
                    ClientReference = request.ClientReference,
                    PaymentStatus = PaymentStatus.Pending,
                    PaymentType = PaymentType.BillPayment,
                    BeneficiaryCustomerId = request.CustomerId,
                    ServerReference = GenerateServerReference(),
                    BillerId = request.BillerId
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
                    return;
                }

                payment.PaymentStatus = PaymentStatus.Paid;
                payment.ErrorCode = paymentResponse.Error.ErrorCode;
                await _paymentDAO.Update(payment);

                if (request.SaveBeneficiary)
                {
                    var beneficiary = new Beneficiary
                    {
                        UserId = userId,
                        AccountId = request.CustomerId,
                        BillerId = request.BillerId,
                        BillerName = request.BillerName,
                        ProductCode = request.PaymentCode,
                        ProductName = request.ProductName,
                        IsActive = true,
                        Reference = Guid.NewGuid().ToString(),
                        BeneficiaryType = BeneficiaryType.BillPayments
                    };
                    await _paymentBeneficiaryDAO.Add(beneficiary).ConfigureAwait(false);
                }
            }
            catch (Exception e)
            {
                _logger.LogError("Error At MultipleTransferAsync", e);
            }
        }
    }
}
