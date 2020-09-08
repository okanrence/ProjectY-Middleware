using Microsoft.Extensions.Logging;
using ProjectY.Middleware.Shared.DAO;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared.Services;
using ProjectY.Middleware.Shared;
using System.Linq;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Processors.BankBranchServices;
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Processors.BankingService;

namespace ProjectY.Middleware.Core.Implementations
{
    public class CardsService : ICardService
    {
        private readonly ICardRequestProcessor _processor;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<CardsService> _logger;
        private readonly ICardRequestDAO _cardRequestDAO;
        private readonly IUserDAO _userDAO;
        private readonly ICryptoProvider _cryptoProvider;
        private readonly IPostBridgeProcessor _postBridgeProvider;
        private readonly IBankBranchProcessor _bankBranchProcessor;
        private readonly IBankingServicesProcessor _bankingServicesProcessor;
        private readonly ICacheProvider _cacheProvider;
        private readonly ICacheOptionsProvider _cacheOptionsProvider;

        public CardsService(ICardRequestProcessor cmProvider, IMessageProvider messageProvider, ILogger<CardsService> logger,
                                          ICardRequestDAO cardRequestDAO, IUserDAO userDAO, ICryptoProvider cryptoProvider,
                                          IPostBridgeProcessor postBridgeProvider, IBankBranchProcessor bankBranchProcessor,
                                          IBankingServicesProcessor bankingServicesProcessor, ICacheProvider cacheProvider,
                                          ICacheOptionsProvider cacheOptionsProvider)
        {
            _processor = cmProvider;
            _messageProvider = messageProvider;
            _logger = logger;
            _cardRequestDAO = cardRequestDAO;
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _postBridgeProvider = postBridgeProvider;
            _bankingServicesProcessor = bankingServicesProcessor;
            _bankBranchProcessor = bankBranchProcessor;
            _cacheProvider = cacheProvider;
            _cacheOptionsProvider = cacheOptionsProvider;
        }

        public async Task<PayloadResponse<CardResponseDTO>> RequestCard(Shared.DTOs.CardRequest request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new PayloadResponse<CardResponseDTO>(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<PayloadResponse<CardResponseDTO>>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            var validatePin = await ValidatePin(request.Pin, user.Pin, user.PinSalt);

            if (!validatePin.IsSuccessful)
            {
                response.FaultType = validatePin.FaultType;
                response.Error = validatePin.Error;
                return response;

            }
            var cardRequest = new Shared.Models.CardRequest
            {
                UserId = userId,
                AccountNumber = request.AccountNumber,
                BranchCode = request.BranchCode,
                CardType = request.CardType,
                RequestStatus = Status.Pending
            };

            cardRequest.Id = await _cardRequestDAO.Add(cardRequest);

            var cardRequestDTO = new CardRequestDTO()
            {
                AccountNumber = request.AccountNumber,
                CardType = request.CardType,
                BranchCode = request.BranchCode
            };

            var serviceResponse = await _processor.RequestCard(cardRequestDTO);
            if (!serviceResponse.IsSuccessful)
            {
                cardRequest.RequestStatus = Status.RequestFailed;
                cardRequest.ErrorMessage = serviceResponse.Error?.Description;
                cardRequest.ConfirmationNumber = string.Empty;
                await _cardRequestDAO.Update(cardRequest);

                return ErrorResponse.Create<PayloadResponse<CardResponseDTO>>(
                        FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                        serviceResponse.Error.Description);
            }

            cardRequest.ConfirmationNumber = serviceResponse.GetPayload().ConfirmationID;
            cardRequest.RequestStatus = Status.RequestLoggedSuccesfully;

            await _cardRequestDAO.Update(cardRequest);

            response.IsSuccessful = true;

            return response;
        }

        private async Task<BasicResponse> ValidatePin(string Pin, string userPin, string userPinSalt)
        {
            var response = new BasicResponse(false);
            var verifyPin = await _cryptoProvider.AreEqualAsync(Pin, userPin, userPinSalt);
            if (!verifyPin)
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.UNAUTHORIZED,
                        ResponseCodes.INCORRECT_TRANSACTION_PIN,
                        _messageProvider.GetMessage(ResponseCodes.INCORRECT_TRANSACTION_PIN));
            }

            response.IsSuccessful = true;
            return response;
        }

        public async Task<PayloadResponse<IEnumerable<CardRequestStatusDTO>>> GetCardRequests(long userId)
        {
            var response = new PayloadResponse<IEnumerable<CardRequestStatusDTO>>(false);

            var requests = await _cardRequestDAO.FindByUserId(userId);
            var payload = requests.Select(e => new CardRequestStatusDTO
            {
                AccountNumber = e.AccountNumber,
                BranchCode = e.BranchCode,
                CardType = e.CardType,
                RequestStatus = e.RequestStatus
            });

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }

        public async Task<BasicResponse> BlockCard(Shared.DTOs.BlockCardRequest request, long userId)
        {
            _logger.LogInformation($"{nameof(request)} => {Util.SerializeAsJson(request)}");

            var response = new BasicResponse(false);

            if (!request.IsValid(out var sourceModel))
            {
                return ErrorResponse.Create<BasicResponse>(
                        FaultMode.CLIENT_INVALID_ARGUMENT,
                        ResponseCodes.INVALID_INPUT_PARAMETER,
                        $"{_messageProvider.GetMessage(ResponseCodes.INVALID_INPUT_PARAMETER)} -{sourceModel}");
            };

            var user = await _userDAO.Find(userId);

            var validatePin = await ValidatePin(request.Pin, user.Pin, user.PinSalt);

            if (!validatePin.IsSuccessful)
            {
                response.FaultType = validatePin.FaultType;
                response.Error = validatePin.Error;
                return response;

            }

            return await _postBridgeProvider.BlockCard(request.AccountNumber, request.CardPrefix, request.CardSuffix);

        }

        public async Task<PayloadResponse<IEnumerable<StateDTO>>> GetStatesAsync()
        {
            var response = new PayloadResponse<IEnumerable<StateDTO>>(false);

            IEnumerable<StateDTO> payload = null;

            var cacheOptions = _cacheOptionsProvider.GetOptions(CacheEnum.BankBranches);
            var cachedBranches = await _cacheProvider.Get<IEnumerable<BranchDetailsResponse>>(cacheOptions.Identifier);

            if (cachedBranches != null)
            {
                var states = cachedBranches.Distinct(new ItemEqualityComparer()).ToList();
                payload = states.Select(x => new StateDTO { Name = x.StateName, Code = x.StateCode }).ToList();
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

                var states = newCacheBranches.Distinct(new ItemEqualityComparer()).ToList();
                payload = states.Select(x => new StateDTO { Code = x.StateCode, Name = x.StateName }).ToList();                
            }

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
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
                var branches = cachedBranches.Where(x => x.StateCode == stateCode);
                payload = branches.Select(x => new BranchDTO { Code = x.BranchCode, Name = x.BranchName }).ToList();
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
    }

    public class ItemEqualityComparer : IEqualityComparer<BranchDetailsResponse>
    {
        public bool Equals(BranchDetailsResponse x, BranchDetailsResponse y)
        {
            return x.StateName == y.StateName; ;
        }

        public int GetHashCode(BranchDetailsResponse obj)
        {
            return obj.StateName.GetHashCode();
        }
    }
}
