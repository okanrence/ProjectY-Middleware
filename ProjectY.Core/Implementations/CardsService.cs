using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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

namespace ProjectY.Middleware.Core.Implementations
{
    public class CardsService : ICardService
    {
        private readonly ICardRequestProcessor _processor;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<CardsService> _logger;
        private readonly ICardRequestDAO _cardRequestDAO;
        private readonly IUserDAO _userDAO;
        public CardsService(ICardRequestProcessor cmProvider, IMessageProvider messageProvider, ILogger<CardsService> logger,
                                          ICardRequestDAO cardRequestDAO, IUserDAO userDAO)
        {
            _processor = cmProvider;
            _messageProvider = messageProvider;
            _logger = logger;
            _cardRequestDAO = cardRequestDAO;
            _userDAO = userDAO;
        }

        public async Task<BasicResponse> RequestCard(Shared.DTOs.CardRequest request, long userId)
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

            // var user = await _userDAO.Find(userId);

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
                await _cardRequestDAO.Update(cardRequest);

                return ErrorResponse.Create<PayloadResponse<CreateComplaintResponseDTO>>(
                        FaultMode.SERVER, serviceResponse.Error.ErrorCode,
                        serviceResponse.Error.Description);
            }

            cardRequest.RequestStatus = Status.RequestLoggedSuccesfully;
            await _cardRequestDAO.Update(cardRequest);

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

    }
}
