using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.BillPayments.Categories;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
        public BillPaymentsProcessor(IOptions<SystemSettings> systemSettings, IOptions<BillPaymentSettings> billPaymentsSettings, IHttpClientFactory factory, ILogger<BillPaymentsProcessor> logger)
        {
            _systemSettings = systemSettings.Value;
            _billPaymentsSettings = billPaymentsSettings.Value;
            _client = factory.CreateClient("HttpMessageHandler");
            _client.BaseAddress = new Uri(_billPaymentsSettings.BaseUrl);
            _client.DefaultRequestHeaders.Add("Api-Key", _billPaymentsSettings.ApiKey);
            _logger = logger;
        }


        protected async Task<T> PostMessage<T, U>(U request, string path)
        {
            var input = Util.SerializeAsXml(request);
            _logger.LogInformation($"REQUEST: {input}");
            var message = new StringContent(input, Encoding.UTF8, "application/xml");
            var rawResponse = await _client.PostAsync(path, message);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"BMS Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure"); //TODO: Replace with gateway error
            }
            return Util.DeserializeAsXml<T>(body);
        }

        protected async Task<T> PostMessage<T>(string path)
        {

            var rawResponse = await _client.PostAsync(path, null);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"BMS Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure"); //TODO: Replace with gateway error
            }
            return Util.DeserializeAsXml<T>(body);
        }

        public async Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategories()
        {
            var response = new PayloadResponse<IEnumerable<BillerCategoryDTO>>(false);
            var serviceResponse = await PostMessage<GetCategoriesResponse>("billsPayment/GetRevision");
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
    }
}
}
