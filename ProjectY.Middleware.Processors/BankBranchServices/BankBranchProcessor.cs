using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Processors.BankingServices;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.BankBranchServices
{
    public class BankBranchProcessor : IBankBranchProcessor
    {
        private readonly HttpClient _client;
        private readonly FbnMobileUtilitySettings _fbnMobileSettings;
        private readonly ILogger _logger;
        internal const string _prefix = "FBN_M";

        public BankBranchProcessor(IOptions<FbnMobileUtilitySettings> fbnMobileSettings, IHttpClientFactory factory,
                                                ILogger<FbnMobileUtilitySettings> logger)
        {
            _fbnMobileSettings = fbnMobileSettings.Value;
            _client = factory.CreateClient("HttpMessageHandler");
            BuildCMClient();
            _logger = logger;
        }

        private void BuildCMClient()
        {
            _client.BaseAddress = new Uri(_fbnMobileSettings.BaseUrl);
            _client.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        protected async Task<T> GetMessage<T>(string path) where T : BaseResponse
        {
            var rawResponse = await _client.GetAsync(path);
            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"States/bank-branches Response : {body}");

            try
            {
                var result = Util.DeserializeFromJson<T>(body);

                return result;
            }
            catch (Exception e)
            {
                _logger.LogInformation($"Error deserializing states/bank-branches response: {e}");
                throw new Exception("Failed to deserialize states/bank-branches response.");
            }

        }

        public async Task<PayloadResponse<IEnumerable<BranchDTO>>> GetBranchesByState(string stateCode)
        {
            var response = new PayloadResponse<IEnumerable<BranchDTO>>(false); 

            var serviceResponse = await GetMessage<BranchesResponse>($"GetBranches?request.Statecode={stateCode}");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}",
                    Description = serviceResponse.ResponseMessage
                };
                return response;
            }

            var branches = new List<BranchDTO>();
            foreach (var branch in serviceResponse.Branches)
            {
                branches.Add(new BranchDTO { Code = branch.Code, Name = branch.Name });
            }

            response.IsSuccessful = true;
            response.SetPayload(branches);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<StateDTO>>> GetStates()
        {
            var response = new PayloadResponse<IEnumerable<StateDTO>>(false);

            var serviceResponse = await GetMessage<StatesResponse>("GetStates");
            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}",
                    Description = serviceResponse.ResponseMessage
                };
                return response;
            }

            var states = new List<StateDTO>();
            foreach (var state in serviceResponse.States)
            {
                states.Add(new StateDTO { Code = state.Code, Name = state.Name });
            }

            response.IsSuccessful = true;
            response.SetPayload(states);
            return response;
        }
    }
}
