using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Processors.PostBridge;
using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared.Services;

namespace ProjectY.Middleware.Processors.PostBridge
{
    public class PostBridgeProcessor : IPostBridgeProcessor
    {

        private readonly ChannelFactory<IService> _factory;
        private readonly IService _serviceProxy;
        private readonly PostBridgeSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<PostBridgeProcessor> _logger;
        private const string POSITILION_SUCCESS_CODE = "00";
        private const string PANKEY = "CardPAN", PINKEY = "Pin";

        internal const string _prefix = "PVC";


        private readonly HttpClient _client;
        public PostBridgeProcessor(IOptions<PostBridgeSettings> settings, IMessageProvider messageProvider, IHttpClientFactory factory, ILogger<PostBridgeProcessor> logger)
        {

            _settings = settings.Value;
            _factory = new ChannelFactory<IService>(new BasicHttpBinding(BasicHttpSecurityMode.None), new EndpointAddress(_settings.PostillionUrl));
            _factory.Credentials.ServiceCertificate.SslCertificateAuthentication =
               new X509ServiceCertificateAuthentication()
               {
                   CertificateValidationMode = X509CertificateValidationMode.None,
                   RevocationMode = System.Security.Cryptography.X509Certificates.X509RevocationMode.NoCheck
               };
            _serviceProxy = _factory.CreateChannel();
            _messageProvider = messageProvider;
            _logger = logger;


            _client = factory.CreateClient("HttpMessageHandler");
            _client.BaseAddress = new Uri(_settings.CardVerifierUrl);
        }

        public async Task<PayloadResponse<IEnumerable<AccountCardsDTO>>> GetAccountCardsAsync(string accountNumber)
        {
            var result = new PayloadResponse<IEnumerable<AccountCardsDTO>>();
            var response = await _serviceProxy.GetActiveCardsLinkedToAccountAsync(accountNumber);

            _logger.LogInformation($"GetActiveCardsLinkedToAccountAsync Response = {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");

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

        public async Task<PayloadResponse<IEnumerable<CustomerCardsDto>>> GetCardsOnAccountsAsync(string[] accountNumbers)
        {
            var result = new PayloadResponse<IEnumerable<CustomerCardsDto>>();
            var response = await _serviceProxy.GetActiveCardsLinkedToMulitpleAccountsAsync(accountNumbers);

            _logger.LogInformation($"GetActiveCardsLinkedToMulitpleAccountsAsync Response = {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");

            if (response.ResponseCode != POSITILION_SUCCESS_CODE)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<CustomerCardsDto>>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.NO_CARDS_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_CARDS_FOUND));
            }

            if (response.Cards == null || !response.Cards.Any())
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<CustomerCardsDto>>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.NO_CARDS_FOUND, _messageProvider.GetMessage(ResponseCodes.NO_CARDS_FOUND));
            }

            var accountCards = response.Cards.Select(x => new CustomerCardsDto { MaskedPan = Util.MaskPan(x.cardPan) });
            result.IsSuccessful = true;
            result.SetPayload(accountCards);
            return result;

        }



        private async Task<BasicResponse> ValidateCardPin(string pan, string pin)
        {
            var request = new CardVerificationRequest
            {
                KeyValueList = new List<KeyValue>() { new KeyValue() { Key = PANKEY, Value = pan},
                    new KeyValue() { Key = PINKEY, Value = pin } }
            };

            var response = new BasicResponse(false);

            var input = Util.SerializeAsJson(request);
            _logger.LogInformation($"ValidatePinResponse => {input}");
            var message = new StringContent(input, Encoding.UTF8, "application/json");

            var rawResponse = await _client.PostAsync("validate", message);

            var body = await rawResponse.Content.ReadAsStringAsync();
            _logger.LogInformation($"ValidatePinResponse => {body}");

            if (!rawResponse.IsSuccessStatusCode)
            {
                throw new Exception("PVC Service invocation failure"); //TODO: Replace with gateway error
            }
            var serviceResponse = Util.DeserializeFromJson<CardVerificationResponse>(body);

            if (!serviceResponse.IsSuccessful())
            {
                response.Error = new ErrorResponse
                {
                    ErrorCode = $"{_prefix}{serviceResponse.ResponseCode}"
                };
                return response;
            }
            response.IsSuccessful = true;
            return response;

        }

        public async Task<BasicResponse> ValidateCardAsync(string accountNumber, string panPrefix, string panSuffix, string pin)
        {
            var result = new BasicResponse(false);

            var accountCardsResponse = await GetAccountCardsAsync(accountNumber);
            if (!accountCardsResponse.IsSuccessful)
            {
                return accountCardsResponse;
            }

            var matchingCard = accountCardsResponse.GetPayload().FirstOrDefault(c => c.CardPan.StartsWith(panPrefix, StringComparison.Ordinal)
                                                    && c.CardPan.EndsWith(panSuffix, StringComparison.Ordinal));

            if (matchingCard == null || string.IsNullOrEmpty(matchingCard.CardPan))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CARD_MISMATCH, _messageProvider.GetMessage(ResponseCodes.CARD_MISMATCH));
            }

            return await ValidateCardPin(matchingCard.CardPan, pin);
        }

        public async Task<BasicResponse> BlockCard(string accountNumber, string panPrefix, string panSuffix)
        {
            var result = new BasicResponse(false);

            var accountCardsResponse = await GetAccountCardsAsync(accountNumber);
            if (!accountCardsResponse.IsSuccessful)
            {
                return accountCardsResponse;
            }

            var matchingCard = accountCardsResponse.GetPayload().FirstOrDefault(c => c.CardPan.StartsWith(panPrefix, StringComparison.Ordinal)
                                                    && c.CardPan.EndsWith(panSuffix, StringComparison.Ordinal));

            if (matchingCard == null || string.IsNullOrEmpty(matchingCard.CardPan))
            {
                return ErrorResponse.Create<BasicResponse>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CARD_MISMATCH, _messageProvider.GetMessage(ResponseCodes.CARD_MISMATCH));
            }

            var response = await _serviceProxy.HotlistCardAsync(matchingCard.CardPan);

            _logger.LogInformation($"ValidatePinResponse => {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");

            if (response.ResponseCode != POSITILION_SUCCESS_CODE)
            {
                return ErrorResponse.Create<PayloadResponse<IEnumerable<AccountCardsDTO>>>(FaultMode.INVALID_OBJECT_STATE, ResponseCodes.CARD_ERROR, _messageProvider.GetMessage(ResponseCodes.CARD_ERROR));
            }

            result.IsSuccessful = true;
            return result;

        }
    }
}
