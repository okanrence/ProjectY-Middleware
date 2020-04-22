using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.PostBridge;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.PostBridge
{
    public class PostBridgeServiceProvider : IPostBridgeProvider
    {

        private readonly ChannelFactory<IService> _factory;
        private readonly IService _serviceProxy;
        private readonly Binding _binding;
        private readonly PostBridgeSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private const string POSITILION_SUCCESS_CODE = "00";
        private const string PANKEY = "CardPAN",
            PINKEY = "Pin",
            VERIFIER_SUCCESS_CODE = "00",
            RESPONSE_CODE_KEY = "ResponseCode";


        private readonly HttpClient _client;
        public PostBridgeServiceProvider(IOptions<PostBridgeSettings> settings, IMessageProvider messageProvider, IHttpClientFactory factory)
        {
            _settings = settings.Value;
            _binding = new BasicHttpBinding(BasicHttpSecurityMode.None);
            _factory = new ChannelFactory<IService>(_binding, new EndpointAddress(_settings.PostillionUrl));
            _serviceProxy = _factory.CreateChannel();
            _messageProvider = messageProvider;

            _client = factory.CreateClient("HttpMessageHandler");
            _client.BaseAddress = new Uri(_settings.CardVerifierUrl);
        }

        public async Task<PayloadResponse<IEnumerable<AccountCardsDTO>>> GetAccountCards(string accountNumber)
        {
            var result = new PayloadResponse<IEnumerable<AccountCardsDTO>>();
            var response = await _serviceProxy.GetActiveCardsLinkedToAccountAsync(accountNumber);
            if (response.ResponseCode != POSITILION_SUCCESS_CODE)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<AccountCardsDTO>>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.NO_CARDS_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_CARDS_FOUND));
            }

            if (response.Cards == null || !response.Cards.Any())
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<AccountCardsDTO>>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.NO_CARDS_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_CARDS_FOUND));
            }

            var accountCards = response.Cards.Select(y => new AccountCardsDTO { CardPan = y.cardPan, CardStatus = y.cardStatus });
            result.IsSuccessful = true;
            result.SetPayload(accountCards);
            return result;
        }

        private async Task<BasicResponse> PostRequest<U>(U request, string path)
        {
            var response = new BasicResponse(false);

            var input = Util.SerializeAsJson(request);
            var message = new StringContent(input, Encoding.UTF8, "application/json");

            var rawResponse = await _client.PostAsync(path, message);
            var result = Util.DeserializeFromJson<Dictionary<string, string>>(await rawResponse.Content.ReadAsStringAsync());

            if (rawResponse.IsSuccessStatusCode)
            {
                response.IsSuccessful = VERIFIER_SUCCESS_CODE.Equals(result[RESPONSE_CODE_KEY]);

            }
            else
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.POSTILLON_ERROR, _messageProvider.GetMessage(ResponseCodes.POSTILLON_ERROR)); //TODO:Return actual error from service
            }
            return response;
        }
        private async Task<BasicResponse> ValidateCardPin(string pan, string pin)
        {
            var request = new CardVerificationRequest();
            request.KeyValues.Add(new KeyValue
            {
                Key = PANKEY,
                Value = pan
            });

            request.KeyValues.Add(new KeyValue
            {
                Key = PINKEY,
                Value = pin
            });


            return await PostRequest(request, "validate");

        }

        public async Task<BasicResponse> ValidateCard(string accountNumber, string panPrefix, string panSuffix, string pin)
        {
            var result = new BasicResponse(false);

            var accountCardsResponse = await GetAccountCards(accountNumber);
            if (!accountCardsResponse.IsSuccessful)
            {
                return accountCardsResponse;
            }

            var matchingCard = accountCardsResponse.GetPayload().FirstOrDefault(c => c.CardPan.StartsWith(panPrefix, StringComparison.Ordinal)
                                                    && c.CardPan.EndsWith(panSuffix, StringComparison.Ordinal));

            if (matchingCard == null || string.IsNullOrEmpty(matchingCard.CardPan))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.NO_MATCHING_CARDS_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_MATCHING_CARDS_FOUND));
            }

            return await ValidateCardPin(matchingCard.CardPan, pin);
        }
    }
}
