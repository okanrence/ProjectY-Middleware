using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeAccountOpeningProvider : IAccountOpeningProvider
    {
        public Task<PayloadResponse<NewAccountDTO>> CreateAccount(string bvn, string mobileNumber, string DateOfBirth)
        {
            var payload = new NewAccountDTO()
            {
                AccountNumber = "01234567890"
            };
            var response = new PayloadResponse<NewAccountDTO>(true);
            response.SetPayload(payload);
            return Task.FromResult(response);
        }
    }
}
