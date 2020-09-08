using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Implementations
{
    public class BankUtilityService : IBankUtilityService
    {

        private readonly IBankingServicesProcessor _bankingServicesProcessor;
        private readonly ICacheProvider _cacheProvider;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;
        private readonly IMessageProvider _messageProvider;
        public BankUtilityService(IBankingServicesProcessor bankingServicesProcessor, ICacheProvider cacheProvider,
                                  ICacheOptionsProvider cacheOptionsProvider, IMessageProvider messageProvider)
        {
            _bankingServicesProcessor = bankingServicesProcessor;
            _cacheOptionsProvider = cacheOptionsProvider;
            _cacheProvider = cacheProvider;
            _messageProvider = messageProvider;
        }

        public async Task<PayloadResponse<IEnumerable<BranchDTO>>> GetBranchesAsync(string stateCode)
        {
            var response = new PayloadResponse<IEnumerable<BranchDTO>>(false);

            if (!int.TryParse(stateCode, out int num))
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<BranchDTO>>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} - stateCode");
            }

            IEnumerable<BranchDTO> payload = null;

            var cacheOptions = _cacheOptionsProvider.GetOptions(CacheEnum.BankBranches);
            var cachedBranches = await _cacheProvider.Get<IEnumerable<BranchDetailsResponse>>(cacheOptions.Identifier);

            if (cachedBranches != null)
            {
                payload = cachedBranches.Where(x => x.StateCode == stateCode)
                                        .Select(x => new BranchDTO { Code = x.BranchCode, Name = x.BranchName })
                                        .OrderBy(x => x.Name).ToList();
            }
            else
            {
                var serviceResponse = await _bankingServicesProcessor.GetBranches();
                if (!serviceResponse.IsSuccessful)
                {
                    return ErrorResponse.Create<PayloadResponse<IEnumerable<BranchDTO>>>(
                            FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                            serviceResponse.Error.Description);
                }

                var newCacheBranches = serviceResponse.GetPayload();
                await _cacheProvider.Set(cacheOptions.Identifier, newCacheBranches.ToList(), cacheOptions);

                payload = newCacheBranches.Where(x => x.StateCode == stateCode)
                                          .Select(x => new BranchDTO { Code = x.BranchCode, Name = x.BranchName })
                                          .OrderBy(x => x.Name).ToList();
            }


            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<StateDTO>>> GetStatesAsync()
        {
            var response = new PayloadResponse<IEnumerable<StateDTO>>(false);

            IEnumerable<StateDTO> payload = null;

            var cacheOptions = _cacheOptionsProvider.GetOptions(CacheEnum.BankBranches);
            var cachedBranches = await _cacheProvider.Get<IEnumerable<BranchDetailsResponse>>(cacheOptions.Identifier);

            if (cachedBranches != null)
            {
                payload = cachedBranches
                                .GroupBy(x => new { x.StateCode, x.StateName })
                                .Select(x => new StateDTO { Name = x.Key.StateName, Code = x.Key.StateCode }).ToList();
            }
            else
            {
                var serviceResponse = await _bankingServicesProcessor.GetBranches();
                if (!serviceResponse.IsSuccessful)
                {
                    return ErrorResponse.Create<PayloadResponse<IEnumerable<StateDTO>>>(
                            FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                            serviceResponse.Error.Description);
                }

                var newCacheBranches = serviceResponse.GetPayload();
                await _cacheProvider.Set(cacheOptions.Identifier, newCacheBranches.ToList(), cacheOptions);

                payload = newCacheBranches
                            .GroupBy(x => new { x.StateCode, x.StateName })
                            .Select(x => new StateDTO { Name = x.Key.StateName, Code = x.Key.StateCode }).ToList();
            }

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }
    }
}
