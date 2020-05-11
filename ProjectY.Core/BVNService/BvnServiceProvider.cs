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

namespace ProjectY.Middleware.Core.BVNService
{
    public class BvnServiceProvider : IBvnServiceProvider
    {

        private readonly ChannelFactory<IService> _factory;
        private readonly IService _serviceProxy;
        private readonly BVNProviderSettings _bnvSettings;
        private readonly IMessageProvider _messageProvider;

        public BvnServiceProvider(IOptions<BVNProviderSettings> bnvSettings, IMessageProvider messageProvider)
        {
            _bnvSettings = bnvSettings.Value;
            _factory = new ChannelFactory<IService>(new BasicHttpBinding(BasicHttpSecurityMode.None), new EndpointAddress(_bnvSettings.BaseUrl));
            _serviceProxy = _factory.CreateChannel();
            _messageProvider = messageProvider;
        }

        public async Task<PayloadResponse<BvnDetailsDTO>> GetBVNDetails(string bvn)
        {
            var result = new PayloadResponse<BvnDetailsDTO>(false);
            var response = await _serviceProxy.ValidateBVNAsync(bvn);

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
