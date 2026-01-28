using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Processors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Processors.AdService;

namespace ProjectY.Middleware.Processors.BankingService
{

    public class AdServiceClient : IAdService
    {
        private readonly HttpClient _client;
        private readonly AdSettings _adSettings;
        private readonly SystemSettings _settings;
        readonly ILogger _logger;
        internal const string _prefix = "AD";

        public AdServiceClient(IOptions<AdSettings> adSettings, IHttpClientFactory factory, ILogger<BankingServicesProcessor> logger, IOptions<SystemSettings> settingsProvider)
        {
            _adSettings = adSettings.Value;
            _client = factory.CreateClient("HttpMessageHandler");
            BuildClient();
            _logger = logger;
            _settings = settingsProvider.Value;
        }

        private void BuildClient()
        {
            _client.BaseAddress = new Uri(_adSettings.BaseAddress);
            _client.DefaultRequestHeaders.Add("AppId", _adSettings.AppId);
            _client.DefaultRequestHeaders.Add("AppKey", _adSettings.AppKey);
        }

        protected async Task<T> PostMessage<T, U>(U request, string path)
        {
            var input = Util.SerializeAsJson(request);
            _logger.LogInformation($"REQUEST: {input}");
            var message = new StringContent(input, Encoding.UTF8, "application/json");
            var rawResponse = await _client.PostAsync(path, message);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"AD Service Response : {body}");
            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("Service invocation failure");
            }
            return Util.DeserializeFromJson<T>(body);
        }

        public async Task<PayloadResponse<RmDetails>> GetStaffDetails(string userName)
        {
            var response = new PayloadResponse<RmDetails>(false);

            var request = new UserDetailsRequest()
            {
                CountryId = _settings.CountryId,
                RequestId = GenerateReference(),
                Username = userName
            };

            var serviceResponse = await PostMessage<UserDetailsResponse, UserDetailsRequest>(request, "user/get-user-details-with-username");


            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            response.IsSuccessful = true;
            response.SetPayload(new RmDetails { Name = serviceResponse.DisplayName, Email= serviceResponse.Email, Phone= serviceResponse.MobileNo });
            return response;

        }

        private static string GenerateReference()
        {
            return Guid.NewGuid().ToString();
        }
    }
}
