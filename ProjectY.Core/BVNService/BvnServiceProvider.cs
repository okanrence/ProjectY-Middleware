using Microsoft.Extensions.Options;
using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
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
        private readonly Binding _binding;
        private readonly BVNProviderSettings _bnvSettings;

        public BvnServiceProvider(IOptions<BVNProviderSettings> bnvSettings)
        {
            _bnvSettings = bnvSettings.Value;
            _binding = new BasicHttpBinding(BasicHttpSecurityMode.None);
            _factory = new ChannelFactory<IService>(_binding, new EndpointAddress(_bnvSettings.BaseUrl));
            _serviceProxy = _factory.CreateChannel();
        }

        public async Task<ValidatorResponse> ValidateBVN(string bvn)
        {
            var ans = await _serviceProxy.ValidateBVNAsync(bvn);
            return ans;
        }
    }
}
