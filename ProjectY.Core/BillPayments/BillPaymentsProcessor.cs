using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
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

        public PayloadResponse<IEnumerable<BillerCategoryDTO>> GetBillerCategories()
        {
            throw new NotImplementedException();
        }
    }
}
