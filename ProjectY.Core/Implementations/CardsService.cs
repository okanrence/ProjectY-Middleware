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
using ProjectY.Middleware.Shared.DistributedCache;
using ProjectY.Middleware.Processors.BankingService;
using ProjectY.Middleware.Shared.Enums;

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
        private readonly IBankingServicesProcessor _bankingServicesProcessor;
        private readonly Dictionary<string, string> _cardSchemes;

        public CardsService(ICardRequestProcessor cmProvider, IMessageProvider messageProvider, ILogger<CardsService> logger,
                                          ICardRequestDAO cardRequestDAO, IUserDAO userDAO, ICryptoProvider cryptoProvider,
                                          IPostBridgeProcessor postBridgeProvider, IBankingServicesProcessor bankingServicesProcessor)
        {
            _processor = cmProvider;
            _messageProvider = messageProvider;
            _logger = logger;
            _cardRequestDAO = cardRequestDAO;
            _userDAO = userDAO;
            _cryptoProvider = cryptoProvider;
            _postBridgeProvider = postBridgeProvider;
            _bankingServicesProcessor = bankingServicesProcessor;
            _cardSchemes = CardSchemes();


        }

        private Dictionary<string, string> CardSchemes()
        { 
            //move this to an external datasource
            return new Dictionary<string, string>()
            {
                ["506105"] = "Verve",
                ["549923"] = "Mastercard",
                ["427011"] = "Visa",
                ["519878"] = "Mastercard",
                ["470655"] = "Visa",
                ["470651"] = "Visa",
                ["470652"] = "Visa",
                ["470653"] = "Visa"

            };
        }
        public async Task<BasicResponse> RequestCard(Shared.DTOs.CardRequest request, long userId)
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
                RequestStatus = CardStatus.Pending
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
                cardRequest.RequestStatus = CardStatus.RequestFailed;
                cardRequest.ErrorMessage = serviceResponse.Error?.Description;
                cardRequest.ConfirmationNumber = string.Empty;
                await _cardRequestDAO.Update(cardRequest);

                return ErrorResponse.Create<PayloadResponse<CardResponseDTO>>(
                        FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                        serviceResponse.Error.Description);
            }

            cardRequest.ConfirmationNumber = serviceResponse.GetPayload().ConfirmationID;
            cardRequest.RequestStatus = CardStatus.RequestLoggedSuccesfully;

            await _cardRequestDAO.Update(cardRequest);

            response.IsSuccessful = true;

            return response;
        }

        private async Task<BasicResponse> ValidatePin(string pin, string userPin, string userPinSalt)
        {
            var response = new BasicResponse(false);
            var verifyPin = await _cryptoProvider.AreEqualAsync(pin, userPin, userPinSalt);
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

            if (!requests.Any())
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<CardRequestStatusDTO>>>(
                     FaultMode.SERVER, ResponseCodes.REQUEST_NOT_FOUND,
                      _messageProvider.GetMessage(ResponseCodes.REQUEST_NOT_FOUND));
            }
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

        public async Task<BasicResponse> BlockCard(BlockCardRequest request, long userId)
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

            var validatePin = await ValidatePin(request.TransactionPin, user.Pin, user.PinSalt);

            if (!validatePin.IsSuccessful)
            {
                response.FaultType = validatePin.FaultType;
                response.Error = validatePin.Error;
                return response;

            }

            return await _postBridgeProvider.BlockCard(request.CardPan);

        }

        public async Task<PayloadResponse<IEnumerable<CustomerCardsDto>>> GetCustomerCards(long userId)
        {
            var response = new PayloadResponse<IEnumerable<CustomerCardsDto>>(false);

            var user = await _userDAO.Find(userId);

            var accountsResponse = await _bankingServicesProcessor.GetAccountsAsync(user.Cif);

            if (!accountsResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<CustomerCardsDto>>>(
                                    FaultMode.SERVER, accountsResponse.Error.ErrorCode,
                                     _messageProvider.GetMessage(accountsResponse.Error.ErrorCode));
            }

            var accountNumbers = accountsResponse.GetPayload().Select(x => x.Number).ToArray();

            var cardListResponse = await _postBridgeProvider.GetCardsOnAccountsAsync(accountNumbers);

            if (!cardListResponse.IsSuccessful)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<CustomerCardsDto>>>(
                                    FaultMode.SERVER, cardListResponse.Error.ErrorCode,
                                     _messageProvider.GetMessage(cardListResponse.Error.ErrorCode));

            }

            var payload = cardListResponse.GetPayload();

            foreach (var item in payload)
            {
                item.CardType = _cardSchemes.GetValueOrDefault(item.Pan.Substring(0, 6));
            }

            response.IsSuccessful = true;
            response.SetPayload(payload);
            return response;
        }


    }
}
