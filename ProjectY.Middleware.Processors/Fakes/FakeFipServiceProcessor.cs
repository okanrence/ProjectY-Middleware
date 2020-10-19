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
                new OtherBankDTO{ BankCode ="058", BankName="GTB"},
                new OtherBankDTO{ BankCode ="070", BankName="Fidelity Bank"},
                new OtherBankDTO{ BankCode ="076", BankName="Polaris Bank"},
                new OtherBankDTO{ BankCode ="214", BankName="Fcmb"},
                new OtherBankDTO{ BankCode ="015", BankName="Power Bank"}
            }.AsEnumerable();
           
            return Task.FromResult(otherBanks);
        }

        public Task<PayloadResponse<NameEnquiryResponseDTO>> NameEnquiryAsync(string accountNumber, string bankCode)
        {
            var response = new PayloadResponse<NameEnquiryResponseDTO>(true);
            response.SetPayload(new NameEnquiryResponseDTO { Name = "Thomas Kasali Dragon" });
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<string>> TransferAsync(ExternalTransferDTO request)
        {
            var response = new PayloadResponse<string>(true);
            response.SetPayload("0001109202801011071011113130");
            return Task.FromResult(response);
        }

        Task<PayloadResponse<string>> IFipProcessor.TransferAsync(ExternalTransferDTO request)
        {
            throw new NotImplementedException();
        }
    }
}
