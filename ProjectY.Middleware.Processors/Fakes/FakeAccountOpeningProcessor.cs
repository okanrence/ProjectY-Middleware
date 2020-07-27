using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Processors;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeAccountOpeningProcessor : IAccountOpeningProcessor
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
