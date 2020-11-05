using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Security;
using System.Text;
using System.Threading.Tasks;
using USSDAccountOpening.Service;
using USSDAccountOpening.Utilities;
using ProjectY.Middleware.Shared;

namespace ProjectY.Middleware.Processors.AccountOpening
{
    public class AccountOpeningProvider : IAccountOpeningProcessor
    {

        private readonly ChannelFactory<IAccountOpening> _factory;
        private readonly IAccountOpening _serviceProxy;
        private readonly AccountOpeningSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<AccountOpeningProvider> _logger;
        private const string _SUCCESSCODE = "00"; //confirm actual response code
        private const string _prefix = "AC"; 
        public AccountOpeningProvider(IOptions<AccountOpeningSettings> settings, IMessageProvider messageProvider, ILogger<AccountOpeningProvider> logger)
        {
            _settings = settings.Value;
            _factory = new ChannelFactory<IAccountOpening>(new BasicHttpsBinding(BasicHttpsSecurityMode.Transport), new EndpointAddress(_settings.BaseUrl));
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

        public async Task<PayloadResponse<NewAccountDTO>> CreateAccountAsync(string bvn, string mobileNumber, string DateOfBirth)
        {
            _logger.LogInformation($"BVN =>{bvn}; mobileNumber => {mobileNumber}; DateOfBirth=> {DateOfBirth}");

            var result = new PayloadResponse<NewAccountDTO>(false);
            var response = await _serviceProxy.CreateAccountWithBVNAsync(mobileNumber, bvn, DateOfBirth);
            _logger.LogInformation($"CreateAccountWithBVNAsync Response = {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");

            var responseBody = response?.Response;

            if(responseBody?.ResponseCode != _SUCCESSCODE)
            {
                var responseCode = $"{_prefix}{responseBody?.ResponseCode}";
                return ErrorResponse.Create<PayloadResponse<NewAccountDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, responseCode, _messageProvider.GetMessage(responseCode));
            }

            result.IsSuccessful = true;
            result.SetPayload(new NewAccountDTO { AccountNumber = response.AccountNo });
            return result;
        }

       
    }
}
