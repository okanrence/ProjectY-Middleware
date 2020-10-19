using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Shared;
using ProjectY.Middleware.Processors.CardServices;
using Org.BouncyCastle.Ocsp;
using System.Linq;
using ViaCard.Client;

namespace ProjectY.Middleware.Processors
{
    public class CardServiceProcessor : ICardRequestProcessor
    {

        private readonly ChannelFactory<ThirdPartyAPIServiceSoap> _factory;
        private readonly ThirdPartyAPIServiceSoap _serviceProxy;
        private readonly CardServiceSettings _cardSettings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<CardServiceProcessor> _logger;

        public CardServiceProcessor(IOptions<CardServiceSettings> cardSettings, IMessageProvider messageProvider, ILogger<CardServiceProcessor> logger)
        {

            _cardSettings = cardSettings.Value;
            _factory = new ChannelFactory<ThirdPartyAPIServiceSoap>(new BasicHttpsBinding(BasicHttpsSecurityMode.Transport),
                new EndpointAddress(_cardSettings.Url));
            _factory.Credentials.ServiceCertificate.SslCertificateAuthentication =
                  new X509ServiceCertificateAuthentication()
                  {
                      CertificateValidationMode = X509CertificateValidationMode.None,
                      RevocationMode = System.Security.Cryptography.X509Certificates.X509RevocationMode.NoCheck
                  };
            _serviceProxy = _factory.CreateChannel();
            _messageProvider = messageProvider;
            _logger = logger;
        }

        public async Task<PayloadResponse<CardResponseDTO>> RequestCard(Shared.DTOs.CardRequestDTO cardRequestDTO)
        {
            var result = new PayloadResponse<CardResponseDTO>(false);

            OrderNewCardResponse serviceResponse;
            try
            {
                var request = new OrderNewCardRequest()
                {
                    Body = new OrderNewCardRequestBody()
                    {
                        accountNumbers = new ArrayOfString() { cardRequestDTO.AccountNumber },
                        branchSol = cardRequestDTO.BranchCode,
                        cardTypeID = ((int)cardRequestDTO.CardType).ToString(),
                        channelID = _cardSettings.ChannelId,
                        username = _cardSettings.Username
                    }
                };

                serviceResponse = await _serviceProxy.OrderNewCardAsync(request);
                _logger.LogInformation($"Card Request Response = {Newtonsoft.Json.JsonConvert.SerializeObject(serviceResponse)}");
            }
            catch (Exception e)
            {
                _logger.LogInformation($"Error at Card Request => {e.Message}=>{e.InnerException?.Message} ");
                _logger.LogError("Error at Card Request", e);
                throw;
            }
            var response = serviceResponse?.Body?.OrderNewCardResult;

            if (response == null)
            {
                result.FaultType = FaultMode.GATEWAY_ERROR;
                result.Error = new ErrorResponse()
                {
                    ErrorCode = ResponseCodes.CARD_ERROR,
                    Description =_messageProvider.GetMessage(ResponseCodes.CARD_ERROR)
                };
                return result;
            }

            if (response.UnSuccessfulAccountNumbers != null && response.UnSuccessfulAccountNumbers.Length > 0)
            {
                result.FaultType = FaultMode.GATEWAY_ERROR;
                result.Error = new ErrorResponse()
                {
                    ErrorCode = ResponseCodes.CARD_ERROR,
                    Description = response.UnSuccessfulAccountNumbers.FirstOrDefault().Response
                };
                return result;
            }

            var payload = new CardResponseDTO()
            {
                ConfirmationID = response.ConfirmationID
            };
            result.IsSuccessful = true;

            result.SetPayload(payload);
            return result;
        }
    }
}
