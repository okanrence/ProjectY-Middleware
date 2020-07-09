using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Ocsp;
using ProjectY.Middleware.Core.DAO;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class BillPaymentServices : IBillPaymentServices
    {
        private readonly IBillPaymentsProcessor _billPaymentsProcessor;
        private readonly IBillerCategoryDAO _billerCategoryDAO;
        private readonly IBeneficiaryDAO _paymentBeneficiaryDAO;
        private readonly IBillerProductDAO _billerProductDAO;
        private readonly IBillerDAO _billerDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly SystemSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<BillPaymentServices> _logger;
        private readonly IUserDAO _userDAO;
        private readonly IPaymentDAO _paymentDAO;
        private const string AIRTIME_CATERGORY = "1-B";

        public BillPaymentServices(IBillPaymentsProcessor billPaymentsProcessor, IBillerCategoryDAO billerCategoryDAO, IBeneficiaryDAO paymentBeneficiaryDAO,
            IBillerProductDAO billerProductDAO, IBillerDAO billerDAO, IOptions<SystemSettings> settingsProvider, ICryptoProvider cryptoProvider,
          IMessageProvider messageProvider, ILogger<BillPaymentServices> logger, IUserDAO userDAO, IPaymentDAO paymentDAO)
        {
            _billPaymentsProcessor = billPaymentsProcessor;
            _billerCategoryDAO = billerCategoryDAO;
            _paymentBeneficiaryDAO = paymentBeneficiaryDAO;
            _billerProductDAO = billerProductDAO;
            _billerDAO = billerDAO;
            _cryptoProvider = cryptoProvider;
            _settings = settingsProvider.Value;
            _messageProvider = messageProvider;
            _logger = logger;
            _userDAO = userDAO;
            _paymentDAO = paymentDAO;
        }
        public async Task<PayloadResponse<IEnumerable<BillerDTO>>> GetAirtimeBillersAsync()
        {
            var response = new PayloadResponse<IEnumerable<BillerDTO>>();
            if (_settings.UseLocalBillersProvider)
            {
                var localBillers = await _billerDAO.FindByCategory(AIRTIME_CATERGORY);

                if (!localBillers.Any())
                {
                    return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerDTO>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
                }

                response.IsSuccessful = true;
                var payload = localBillers.Select(x => new BillerDTO() { Id = x.Id, CurrencySymbol = x.CurrencySymbol, CustomerField1 = x.CustomerField1, CustomerField2 = x.CustomerField2, CustomSectionUrl = x.CustomSectionUrl, LogoUrl = x.LogoUrl, Narration = x.Narration, CurrencyCode = x.CurrencyCode, Name = x.Name, ShortName = x.ShortName, SupportEmail = x.SupportEmail, Surcharge = x.Surcharge, CategoryId = x.CategoryId });
                response.SetPayload(payload);

                return response;
            }

            response = await _billPaymentsProcessor.GetBillers(AIRTIME_CATERGORY);
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerDTO>>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategoriesAsync()
        {
            var response = new PayloadResponse<IEnumerable<BillerCategoryDTO>>();
            if (_settings.UseLocalBillersProvider)
            {
                var localCategories = await _billerCategoryDAO.GetAll();

                if (!localCategories.Any())
                {
                    return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerCategoryDTO>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
                }

                response.IsSuccessful = true;
                var payload = localCategories.Select(x => new BillerCategoryDTO() { Id = x.Id, Description = x.Description, Name = x.Name });
                response.SetPayload(payload);

                return response;
            }

            response = await _billPaymentsProcessor.GetBillerCategories();
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerCategoryDTO>>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetBillerProductsAsync(string billerId)
        {
            var response = new PayloadResponse<IEnumerable<BillerProductDTO>>();
            if (_settings.UseLocalBillersProvider)
            {
                var localBillers = await _billerProductDAO.FindByBiller(billerId);

                if (!localBillers.Any())
                {
                    return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerProductDTO>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
                }

                response.IsSuccessful = true;
                var payload = localBillers.Select(x => new BillerProductDTO() { Id = x.Id, BillerId = x.BillerId, Amount = x.Amount, AmountType = x.AmountType, BillerCategoryId = x.BillerCategoryId, BillerName = x.BillerName, BillerType = x.BillerType, Code = x.Code, ConsumerIdField = x.ConsumerIdField, CurrencyCode = x.CurrencyCode, IsAmountFixed = x.IsAmountFixed, ItemFee = x.ItemFee, Name = x.Name, ProductCode = x.PaymentCode });
                response.SetPayload(payload);

                return response;
            }

            response = await _billPaymentsProcessor.GetPaymentItems(billerId);
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerProductDTO>>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }

            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillersAsync(string categoryId)
        {
            var response = new PayloadResponse<IEnumerable<BillerDTO>>();
            if (_settings.UseLocalBillersProvider)
            {
                var localBillers = await _billerDAO.FindByCategory(categoryId);

                if (!localBillers.Any())
                {
                    return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerDTO>>>(FaultMode.REQUESTED_ENTITY_NOT_FOUND, ResponseCodes.REQUEST_NOT_FOUND, _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
                }

                response.IsSuccessful = true;
                var payload = localBillers.Select(x => new BillerDTO() { Id = x.Id, CurrencySymbol = x.CurrencySymbol, CustomerField1 = x.CustomerField1, CustomerField2 = x.CustomerField2, CustomSectionUrl = x.CustomSectionUrl, LogoUrl = x.LogoUrl, Narration = x.Narration, CurrencyCode = x.CurrencyCode, Name = x.Name, ShortName = x.ShortName, SupportEmail = x.SupportEmail, Surcharge = x.Surcharge, CategoryId = x.CategoryId });
                response.SetPayload(payload);

                return response;
            }

            response = await _billPaymentsProcessor.GetBillers(categoryId);
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BillerDTO>>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }

            return response;
        }

        public Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetRecentBillerProductsAsync(string billerId, long userId)
        {
            throw new NotImplementedException();
        }

        public async Task<BasicResponse> PayBillAsync(AuthenticatedBillPayment request, long userId)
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

            var payment = new Payment
            {
                UserId = userId,
                SourceAccountNumber = request.SourceAccountNumber,
                BillerId = request.BillerId,
                PaymentCode = request.PaymentCode,
                Amount = request.Amount,
                Narration = "Sample Narration",
                ClientReference = request.ClientReference,
                PaymentStatus = PaymentStatus.Pending,
                PaymentType = PaymentType.BillPayment,
                DateCreated = DateTime.Now,
                ServerReference = GenerateServerReference()
            };

            payment.Id = await _paymentDAO.Add(payment);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<BasicResponse>(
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

                return ErrorResponse.Create<BasicResponse>(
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

                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, paymentResponse.Error.ErrorCode, _messageProvider.GetMessage(paymentResponse.Error.ErrorCode));
            }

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
                    DateCreated = DateTime.Now,
                    Reference = Guid.NewGuid().ToString(),
                    BeneficiaryType = BeneficiaryType.BillPayments
                };

                await _paymentBeneficiaryDAO.Add(beneficiary);
            }
            var payload = paymentResponse.GetPayload();
            payment.PaymentStatus = (PaymentStatus)payload.Status; //Danger!
            await _paymentDAO.Update(payment);

            response.IsSuccessful = true;
            return response;
        }

        private long GenerateServerReference()
        {
            return DateTime.Now.Ticks;
        }
        public Task<BasicResponse> RefreshLocalCache()
        {
            throw new NotImplementedException();
        }

        public async Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomerAsync(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                return ErrorResponse.Create<PayloadResponse<CustomerValidationDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - Customer Id.");
            }

            var response = await _billPaymentsProcessor.ValidateCustomer(customerId);
            if (!response.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<CustomerValidationDTO>>(FaultMode.INVALID_OBJECT_STATE, response.Error.ErrorCode, _messageProvider.GetMessage(response.Error.ErrorCode));
            }

            return response;
        }

        public async Task<BasicResponse> PayBeneficiaryAsync(BeneficiaryBillPayment request, long userId)
        {
           

            if (request.IsValid(out var sourceModel) == false)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var beneficiary = await _paymentBeneficiaryDAO.FindByReference(request.BenefciaryReference);

            if (beneficiary == null)
            {
                return ErrorResponse.Create<BasicResponse>(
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

        public async Task<BasicResponse> PaySelfAsync(BillPaymentRequest request, long userId)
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

            var payment = new Payment
            {
                UserId = userId,
                SourceAccountNumber = request.SourceAccountNumber,
                BillerId = request.BillerId,
                PaymentCode = request.PaymentCode,
                Amount = request.Amount,
                Narration = "Sample Narration", //get narratiuon format
                ClientReference = request.ClientReference,
                PaymentStatus = PaymentStatus.Pending,
                PaymentType = PaymentType.BillPayment,
                DateCreated = DateTime.Now,
                ServerReference = GenerateServerReference()
            };

            payment.Id = await _paymentDAO.Add(payment);

            if (string.IsNullOrEmpty(user.Pin))
            {
                return ErrorResponse.Create<BasicResponse>(
                       FaultMode.INVALID_OBJECT_STATE,
                       ResponseCodes.NO_PIN,
                       _messageProvider.GetMessage(ResponseCodes.NO_PIN));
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

                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, paymentResponse.Error.ErrorCode, _messageProvider.GetMessage(paymentResponse.Error.ErrorCode));
            }

            var payload = paymentResponse.GetPayload();
            payment.PaymentStatus = (PaymentStatus)payload.Status; 
            await _paymentDAO.Update(payment);

            response.IsSuccessful = true;
            return response;

        }

    }
}
