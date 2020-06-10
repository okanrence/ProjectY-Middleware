using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeFipServiceProvider : IFipServiceProvider
    {
        public Task<PayloadResponse<NameEnquiryResponseDTO>> NameEnquiry(string accountNumber, string bankCode)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(true);
            response.SetPayload(new NameEnquiryResponseDTO { Name = "JohnDoe At AnotherBank" });
            return Task.FromResult(response);
        }

        public Task<BasicResponse> Transfer(ExternalBankTransferDTO request)
        {
            return Task.FromResult(new BasicResponse(true));
        }
    }
}
