using ProjectY.Middleware.Processors.BankBranchServices;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors.Fakes
{
    public class FakeBankBranchProcessor : IBankBranchProcessor
    {
        public Task<PayloadResponse<IEnumerable<BankDetailsResponse>>> GetBranchesByState(string stateCode)
        {
            var response = new PayloadResponse<IEnumerable<BankDetailsResponse>>(true);

            var states = new List<BankDetailsResponse>()
            {
                new BankDetailsResponse{Name = "Apapa Branch & IPMAN Cash Centre", Code = "104"},
                new BankDetailsResponse{Name = "MOBIL ROAD", Code = "106 "},
                new BankDetailsResponse{Name = "EPE", Code = "145"},
                new BankDetailsResponse{Name = "IGANMU", Code = "191"},
                new BankDetailsResponse{Name = "Marina", Code = "230"}
            };

            response.SetPayload(states);
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<IEnumerable<StateDetailsResponse>>> GetStates()
        {
            var response = new PayloadResponse<IEnumerable<StateDetailsResponse>>(true);

            var states = new List<StateDetailsResponse>()
            {
                new StateDetailsResponse{Name = "ABIA", Code = "23"},
                new StateDetailsResponse{Name = "ADAMAWA", Code = "04"},
                new StateDetailsResponse{Name = "AKWA-IBOM", Code = "01"},
                new StateDetailsResponse{Name = "ANAMBRA", Code = "02"},
                new StateDetailsResponse{Name = "BAUCHI", Code = "03"},
                new StateDetailsResponse{Name = "BAYELSA", Code = "32"},
                new StateDetailsResponse{Name = "BENUE", Code = "05"},
                new StateDetailsResponse{Name = "BORNO", Code = "06"},
                new StateDetailsResponse{Name = "LAGOS", Code = "15"},
            };

            response.SetPayload(states);
            return Task.FromResult(response);
        }
    }
}
