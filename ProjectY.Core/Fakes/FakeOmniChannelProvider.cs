using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeOmniChannelProvider : IOmniChannelProvider
    {
        public Task<BasicResponse> ActivateProfile(string phoneNumber, string pin, string password, SecretQuestion[] questions)
        {
            return Task.FromResult(new BasicResponse(true));
        }

        public Task<BasicResponse> ReserveProfile(string phoneNumber, string firstName, string lastName, string middleName)
        {
            return Task.FromResult(new BasicResponse(true));
        }
    }
}
