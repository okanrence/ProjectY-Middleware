using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeFipProcessor : IFipProcessor
    {
        public Task<PayloadResponse<double>> GetApplicableChargesAsync(double amount)
        {
            var response = new PayloadResponse<double>(true);
            response.SetPayload(53.50);
            return Task.FromResult(response);
        }

        public Task<IEnumerable<OtherBankDTO>> GetBanksAsync()
        {
            var otherBanks = new List<OtherBankDTO>()
            {
                new OtherBankDTO{ BankCode ="044", BankName="GTB"}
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
