using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using ProjectY.Middleware.Core.BillPayments.Categories;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.Utilities;
using RestSharp;
using RestSharp.Serialization.Xml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;


namespace ProjectY.Middleware.Core.BillPayments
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
            _logger.LogInformation($"Here");

            //var message = new StringContent("", Encoding.UTF8, "text/xml");
            //var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, new Uri(_billPaymentsSettings.BaseUrl + path))
            //{
            //    Version = HttpVersion.Version10,
            //    Content = message
            //};

            //httpRequestMessage.Headers.Connection.Add("Keep-Alive");
        //   _logger.LogInformation($"Raw Request : {JsonConvert.SerializeObject(httpRequestMessage)}");

          //  using var rawResponse = await _client.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead);
            using var rawResponse = await _client.PostAsync(path, null);
            _logger.LogInformation($"Raw Response : {JsonConvert.SerializeObject(rawResponse)}");

            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"BMS Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure");
            }

            return Util.DeserializeAsXml<T>(body);

        }

        //protected async Task<T> PostMessage<T>(string path)
        //{
        //    _logger.LogInformation($"Here");

        //    using (var client = new HttpClient(handler: new HttpClientHandler
        //    {

        //        Proxy = new WebProxy("localhost", 8888),
        //        AllowAutoRedirect = false,
        //        UseDefaultCredentials = true,
        //        ClientCertificateOptions = ClientCertificateOption.Manual,
        //        SslProtocols = System.Security.Authentication.SslProtocols.Tls | System.Security.Authentication.SslProtocols.Tls11 | System.Security.Authentication.SslProtocols.Tls12,
        //        ServerCertificateCustomValidationCallback = (message, cert, chain, policy) =>
        //        {
        //            return true;
        //        }
        //    }))
        //    {


        //        client.BaseAddress = new Uri(_billPaymentsSettings.BaseUrl);
        //        client.DefaultRequestHeaders.Add("Api-Key", _billPaymentsSettings.ApiKey);
        //        client.DefaultRequestHeaders.Add("Accept", "*/*");
        //        client.DefaultRequestHeaders.Connection.Add("Keep-Alive");
        //       // client.DefaultRequestHeaders.Add("Connection", "keep-alive");
        //     //   client.DefaultRequestHeaders.ConnectionClose = false;
        //        //client.DefaultRequestHeaders.Add("Connection", "close");
        //        // client.DefaultRequestHeaders.ConnectionClose = true;

        //        var message = new StringContent("", Encoding.UTF8, "text/xml");
        //        var httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, new Uri(_billPaymentsSettings.BaseUrl + path))
        //        {
        //            Version = HttpVersion.Version11,
        //            Content = message
        //        };

        //        httpRequestMessage.Headers.Connection.Add("Keep-Alive");
        //        // var rawResponse = await _client.SendAsync(httpRequestMessage);
        //        _logger.LogInformation($"Raw Request : {JsonConvert.SerializeObject(httpRequestMessage)}");

        //        using var rawResponse = await client.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead);
        //        _logger.LogInformation($"Raw Response : {JsonConvert.SerializeObject(rawResponse)}");

        //        var body = await rawResponse.Content.ReadAsStringAsync();
        //        _logger.LogInformation($"BMS Response : {body}");
        //        if (!rawResponse.IsSuccessStatusCode)
        //        {
        //            throw new Exception("Service invocation failure");
        //        }

        //        return Util.DeserializeAsXml<T>(body);

        //    }


        //}

        //protected async Task<T> PostMessage<T>(string path)
        //{
        //    string body;
        //    try
        //    {
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        //        var message = new StringContent("", Encoding.UTF8, "text/xml");
        //        var rawResponse = await _client.PostAsync(path, message);
        //        // var rawResponse = await _client.SendAsync(new HttpRequestMessage(HttpMethod.Post, path));
        //        var stream = await rawResponse.Content.ReadAsStreamAsync();
        //        using var reader = new StreamReader(stream);
        //        body = await reader.ReadToEndAsync();
        //        _logger.LogInformation($"BMS Response : {body}");
        //        if (!rawResponse.IsSuccessStatusCode)
        //        {
        //            throw new Exception("Service invocation failure");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError("Error1", ex);
        //        _logger.LogInformation($"Error At PostMessage=>{ex.Message}");
        //        _logger.LogInformation($"Error At PostMessage=>{ex.StackTrace}");
        //        _logger.LogInformation($"Error At PostMessage=>{ex.InnerException?.Message}");
        //        _logger.LogInformation($"Error At PostMessage=>{ex.InnerException?.InnerException?.Message}");
        //        _logger.LogInformation($"Error At PostMessage=>{ex.InnerException?.InnerException?.InnerException?.Message}");
        //        throw;
        //    }

        //    return Util.DeserializeAsXml<T>(body);

        //}

        public async Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategories()
        {
            var response = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(false);

            var serviceResponse = await PostMessage<GetCategoriesResponse>("billsPayment/GetBillerCategories");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var payload = serviceResponse.CategoryList.Categories.Select(x => new BillerCategoryDTO() { Id = x.Id, Name = x.Name, Description = x.Description });
            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        //public async Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategories()
        //{

        //    var client = new RestClient("https://172.16.249.21:8080/api/service/billsPayment/GetBillerCategories")
        //    {
        //        Timeout = -1
        //    };
        //    client.UseDotNetXmlSerializer();
        //    var request = new RestRequest(Method.POST);
        //    request.AddHeader("Api-Key", "Zu25ETch8WyyzjQmEDVAlqgFSGtTK3t74zq0ufswK35sxPjzi1");
        //    IRestResponse response = await client.ExecuteAsync(request);
        //    _logger.LogInformation($"Response : {response.Content}");
        //    _logger.LogInformation($"Response : {response.StatusCode}");
        //    _logger.LogInformation($"Response : {response.IsSuccessful}");

        //    //  var serviceResponse = await PostMessage<Categories.GetCategoriesResponse>("billsPayment/GetBillerCategories");
        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        var payload = Util.DeserializeAsXml<GetCategoriesResponse>(response.Content);
        //        var payload2 = payload.CategoryList.Categories.Select(x => new BillerCategoryDTO() { Id = x.Id, Name = x.Name, Description = x.Description });
        //        var result = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(true);
        //        result.SetPayload(payload2);

        //        return result;
        //    }
        //    var fd = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(false);
        //    fd.FaultType = FaultMode.SERVER;
        //    fd.Error = new ErrorResponse()
        //    {
        //        ErrorCode = "E043",
        //        Description = "Some Error"
        //    };
        //    return fd;

        //}

        public async Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillers(string categoryId)
        {
            var request = new Billers.GetBillersRequest()
            {
                CategoryId = categoryId,
                TerminalId = _billPaymentsSettings.TerminalId
            };

            var response = new PayloadResponse<IEnumerable<BillerDTO>>(false);
            var serviceResponse = await PostMessage<Billers.GetBillersResponse, Billers.GetBillersRequest>(request, "billsPayment/GetBillers");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }

            var payload = serviceResponse.BillerList?.Category?.Biller?.Select(x => new BillerDTO() { Id = x.Id, CurrencySymbol = x.CurrencySymbol, CustomerField1 = x.CustomerField1, CustomerField2 = x.CustomerField2, CustomSectionUrl = x.CustomSectionUrl, LogoUrl = x.LogoUrl, Narration = x.Narration, QuickTellerSiteUrlName = x.QuickTellerSiteUrlName, CurrencyCode = x.CurrencyCode, Name = x.Name, ShortName = x.ShortName, SupportEmail = x.SupportEmail, Surcharge = x.Surcharge, CategoryId = categoryId });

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
