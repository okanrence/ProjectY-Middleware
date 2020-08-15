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

namespace ProjectY.Middleware.Processors.BVNService
{
    public class BvnProcessor : IBvnProcessor
    {

        private readonly ChannelFactory<IService> _factory;
        private readonly IService _serviceProxy;
        private readonly BVNProviderSettings _bnvSettings;
        private readonly IMessageProvider _messageProvider;
        private readonly ILogger<BvnProcessor> _logger;

        public BvnProcessor(IOptions<BVNProviderSettings> bnvSettings, IMessageProvider messageProvider,ILogger<BvnProcessor> logger)
        {
           
            _bnvSettings = bnvSettings.Value;
            _factory = new ChannelFactory<IService>(new  BasicHttpsBinding(BasicHttpsSecurityMode.Transport), 
                new EndpointAddress(_bnvSettings.BaseUrl));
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

        public async Task<PayloadResponse<BvnDetailsDTO>> GetBvnDetailsAsync(string bvn)
        {
            var result = new PayloadResponse<BvnDetailsDTO>(false);
            ValidatorResponse response = new ValidatorResponse();
            try
            {
                 response = await _serviceProxy.ValidateBVNAsync(bvn);
                _logger.LogInformation($"BVN Validation Response = {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");


            }
            catch (Exception e)
            {
                _logger.LogInformation($"Error at ValidateBVNAsync => {e.Message}=>{e.InnerException?.Message} ");
                _logger.LogError("Error at ValidateBVNAsync", e);
                throw;
            }

            if (response?.Result == null)
            {
                return ErrorResponse.Create<PayloadResponse<BvnDetailsDTO>>(FaultMode.CLIENT_INVALID_ARGUMENT, ResponseCodes.INVALID_BVN, _messageProvider.GetMessage(ResponseCodes.INVALID_BVN));
            }
            var bvnNode = response.Result;

            var payload = new BvnDetailsDTO()
            {
                FirstName = bvnNode.FirstName,
                LastName = bvnNode.LastName,
                MiddleName = bvnNode.MiddleName,
                PhoneNumber = bvnNode.PhoneNumber1 ?? bvnNode.PhoneNumber2,
                Email = bvnNode.Email,
                DateOfBirth = Convert.ToDateTime(bvnNode.DateOfBirth),
                Gender = bvnNode.Gender,
                Title = bvnNode.Title
            };
            result.IsSuccessful = true;

            result.SetPayload(payload);
            return result;
        }


    }
}
