using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using ProjectY.Middleware.Core.Utilities;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using USSDAccountOpening.Service;
using USSDAccountOpening.Utilities;

namespace ProjectY.Middleware.Core.AccountOpening
{
    public class AccountOpeningProvider : IAccountOpeningProvider
    {

        private readonly ChannelFactory<IAccountOpening> _factory;
        private readonly IAccountOpening _serviceProxy;
        private readonly AccountOpeningProviderSettings _settings;
        private readonly IMessageProvider _messageProvider;
        private const string _SUCCESSCODE = "00"; //confirm actual response code
        private const string _prefix = "AC"; 
        public AccountOpeningProvider(IOptions<AccountOpeningProviderSettings> settings, IMessageProvider messageProvider)
        {
            _settings = settings.Value;
            _factory = new ChannelFactory<IAccountOpening>(new BasicHttpBinding(BasicHttpSecurityMode.None), new EndpointAddress(_settings.BaseUrl));
            _serviceProxy = _factory.CreateChannel();
            _messageProvider = messageProvider;
        }

        public async Task<PayloadResponse<NewAccountDTO>> CreateAccount(string bvn, string mobileNumber, string DateOfBirth)
        {
            var result = new PayloadResponse<NewAccountDTO>(false);
            var response = await _serviceProxy.CreateAccountWithBVNAsync(mobileNumber, bvn, DateOfBirth);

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
