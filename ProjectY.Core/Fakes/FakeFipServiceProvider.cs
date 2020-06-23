using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Fakes
{
    public class FakeFipServiceProvider : IFipServiceProvider
    {
        public Task<IEnumerable<OtherBankDTO>> GetBanksAsync()
        {
            var otherBanks = new List<OtherBankDTO>()
            {
                new OtherBankDTO{ BankCode ="01001", BankName="TestBank"}
            }.AsEnumerable();
           
            return Task.FromResult(otherBanks);
        }

        public Task<PayloadResponse<NameEnquiryResponseDTO>> NameEnquiryAsync(string accountNumber, string bankCode)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(true);
            response.SetPayload(new NameEnquiryResponseDTO { Name = "JohnDoe At AnotherBank" });
            return Task.FromResult(response);
        }

        public Task<BasicResponse> TransferAsync(ExternalTransferDTO request)
        {
            return Task.FromResult(new BasicResponse(true));
        }
    }
}
