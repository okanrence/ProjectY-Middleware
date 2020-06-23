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
        public Task<PayloadResponse<NewAccountDTO>> CreateAccountAsync(string bvn, string mobileNumber, string DateOfBirth)
        {
            var payload = new NewAccountDTO()
            {
                AccountNumber = "0123456789"
            };
            var response = new PayloadResponse<NewAccountDTO>(true);
            response.SetPayload(payload);
            return Task.FromResult(response);
        }
    }
}
