using ProjectY.Middleware.Core.Processors;
using ProjectY.Middleware.Processors;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeAdProcessor : IAdService
    {
        public async Task<PayloadResponse<RmDetails>> GetStaffDetails(string userName)
        {
            var rmDetails = new RmDetails()
            {
                Name = "Mrs Account Officer",
                Email = "DoNotCallMeAtNight@iambegging.com",
                Phone = "08012345740"
            };
            var response = new PayloadResponse<RmDetails>(true);
            response.SetPayload(rmDetails);

            return response;
        }

    }
}
