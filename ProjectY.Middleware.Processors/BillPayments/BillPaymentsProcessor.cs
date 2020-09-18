using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using ProjectY.Middleware.Processors.BillPayments.Categories;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Processors.BillPayments
{
    public class BillPaymentsProcessor : IBillPaymentsProcessor
    {
        private readonly SystemSettings _systemSettings;
        private readonly BillPaymentSettings _billPaymentsSettings;
        private readonly HttpClient _client;
        private readonly ILogger<BillPaymentsProcessor> _logger;
        internal const string _prefix = "BMS";
        public BillPaymentsProcessor(IOptions<SystemSettings> systemSettings, IOptions<BillPaymentSettings> billPaymentsSettings, HttpClient client, ILogger<BillPaymentsProcessor> logger)
        {
            _systemSettings = systemSettings.Value;
            _billPaymentsSettings = billPaymentsSettings.Value;
            _client = client;
            _client.BaseAddress = new Uri(_billPaymentsSettings.BaseUrl);
            _client.DefaultRequestHeaders.Add("Api-Key", _billPaymentsSettings.ApiKey);
            client.DefaultRequestHeaders.Connection.Add("Keep-Alive");
            _logger = logger;
        }


        protected async Task<T> PostMessage<T, U>(U request, string path)
        {
            var input = Util.SerializeAsXml(request);
            _logger.LogInformation($"REQUEST: {input}");
            var message = new StringContent(input, Encoding.UTF8, "text/xml");
            var rawResponse = await _client.PostAsync(path, message);


            var body = await rawResponse.Content.ReadAsStringAsync();

            _logger.LogInformation($"BMS Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure");
            }
            return Util.DeserializeAsXml<T>(body);
        }

        protected async Task<T> PostMessage<T>(string path)
        {
            using var rawResponse = await _client.PostAsync(path, null);
            _logger.LogInformation($"Raw Response : {JsonConvert.SerializeObject(rawResponse)}");

            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"BMS Response : {body}");

            var builder = new StringBuilder(body);
            builder = builder.Replace("&", "and");

            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure");
            }

            return Util.DeserializeAsXml<T>(builder.ToString());

        }

        public async Task<PayloadResponse<IEnumerable<CategoryDTO>>> GetBillerCategories()
        {
            var response = new PayloadResponse<IEnumerable<CategoryDTO>>(false);

            var serviceResponse = await PostMessage<GetCategoriesResponse>("billsPayment/GetBillerCategories");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var payload = serviceResponse.CategoryList.Categories.Select(x => new CategoryDTO() { Id = x.Id, Name = x.Name, Description = x.Description });
            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillers(string categoryId = null)
        {
            var request = new Billers.GetBillersRequest()
            {

                TerminalId = _billPaymentsSettings.TerminalId
            };

            if (!string.IsNullOrEmpty(categoryId))
            {
                request.CategoryId = categoryId;
            }

            var response = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(false);
            var serviceResponse = await PostMessage<Billers.GetBillersResponse, Billers.GetBillersRequest>(request, "billsPayment/GetBillers");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var payload = serviceResponse.BillerList?.Categories?.Select(x => new BillerCategoryDTO() { Id = x.Id, Description = x.Description, Billers = x.Biller.Select(b => new BillerDTO() { CurrencyCode = b.CurrencyCode, Id = b.Id, CurrencySymbol = b.CurrencySymbol, CustomerField1 = b.CustomerField1, CustomerField2 = b.CustomerField2, CustomSectionUrl = b.CustomSectionUrl, LogoUrl = b.LogoUrl, Name = b.Name, Narration = b.Narration, QuickTellerSiteUrlName = b.QuickTellerSiteUrlName, ShortName = b.ShortName, SupportEmail = b.SupportEmail, Surcharge = b.Surcharge }).ToArray() });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetPaymentItems(string billerId)
        {
            var request = new PaymentItems.GetPaymentItemsRequest()
            {
                BillerId = billerId,
                TerminalId = _billPaymentsSettings.TerminalId
            };

            var response = new PayloadResponse<IEnumerable<BillerProductDTO>>(false);
            var serviceResponse = await PostMessage<PaymentItems.GetPaymentItemsResponse, PaymentItems.GetPaymentItemsRequest>(request, "billsPayment/GetBillerPaymentItems");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var payload = serviceResponse.PaymentItemList?.PaymentItems?.Select(x => new BillerProductDTO() { Id = x.Id, CurrencySymbol = x.CurrencySymbol, BillerId = x.BillerId, Amount = x.Amount, AmountType = x.AmountType, BillerCategoryId = x.BillerCategoryId, BillerName = x.BillerName, Code = x.Code, ConsumerIdField = x.ConsumerIdField, CurrencyCode = x.CurrencyCode, FormBuilder = x.FormBuilder, IsAmountFixed = x.IsAmountFixed, ItemCurrencyCode = x.ItemCurrencyCode, ItemCurrencySymbol = x.ItemCurrencySymbol, ItemFee = x.ItemFee, Name = x.Name, ProductCode = x.PaymentCode, SortOrder = x.SortOrder });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomer(string customerId)
        {
            var request = new ValidateCustomer.ValidateCustomerRequest()
            {
                CustomerId = customerId,
                TerminalId = _billPaymentsSettings.TerminalId
            };

            var response = new PayloadResponse<CustomerValidationDTO>(false);
            var serviceResponse = await PostMessage<ValidateCustomer.ValidateCustomerResponse, ValidateCustomer.ValidateCustomerRequest>(request, "billsPayment/ValidateCustomer");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var customer = serviceResponse.Customer;

            var payload = new CustomerValidationDTO()
            {
                Address = customer.Details?.Address,
                BasketId = customer.Details?.BasketId,
                CustomerName = customer.Details.CustomerName,
                Amount = customer.Amount,
                AmountType = customer.AmountType,
                AmountTypeDescription = customer.AmountTypeDescription,
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                IsAmountFixed = customer.IsAmountFixed,
                ProductCode = customer.PaymentCode
            };

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<BillPaymentResponseDTO>> SendPaymentAdvice(BillPaymentRequestDTO billPaymentRequest)
        {
            var request = new PaymentAdvice.SendPaymentAdvice
            {
                CustomerId = billPaymentRequest.CustomerId,
                Amount = billPaymentRequest.Amount,
                CustomerAccountNumber = billPaymentRequest.SourceAccountNumber,
                CustomerEmail = billPaymentRequest.CustomerEmail,
                CustomerMobile = billPaymentRequest.CustomerMobile,
                PaymentCode = billPaymentRequest.PaymentCode,
                Narration = billPaymentRequest.Narration,
                RequestReference = billPaymentRequest.Reference,
                TerminalId = _billPaymentsSettings.TerminalId
            };

            var response = new PayloadResponse<BillPaymentResponseDTO>(false);
            var serviceResponse = await PostMessage<PaymentAdvice.BillPaymentResponse, PaymentAdvice.SendPaymentAdvice>(request, "billsPayment/SendBillPaymentAdvice");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var payload = new BillPaymentResponseDTO()
            {
                PaymentMethodReference = serviceResponse.PaymentMethodReference,
                PaymentReference = serviceResponse.PaymentReference,
                Status = serviceResponse.Status,
                StatusDescription = serviceResponse.StatusDescription,
                StatusMessage = serviceResponse.StatusMessage,
                TransactionRef = serviceResponse.TransactionRef
            };

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<string>> GetBillerRevision()
        {
            var response = new PayloadResponse<string>(false);
            var serviceResponse = await PostMessage<GetRevisionsResponse>("billsPayment/GetRevision");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            response.IsSuccessful = true;
            response.SetPayload(serviceResponse.Revision);
            return response;
        }
    }

}
