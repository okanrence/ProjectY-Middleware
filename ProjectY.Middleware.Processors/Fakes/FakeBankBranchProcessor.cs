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
        public Task<PayloadResponse<IEnumerable<BranchDTO>>> GetBranchesByState(string stateCode)
        {
            var response = new PayloadResponse<IEnumerable<BranchDTO>>(true);

            var states = new List<BranchDTO>()
            {
                new BranchDTO{Name = "Apapa Branch & IPMAN Cash Centre", Code = "104"},
                new BranchDTO{Name = "MOBIL ROAD", Code = "106 "},
                new BranchDTO{Name = "EPE", Code = "145"},
                new BranchDTO{Name = "IGANMU", Code = "191"},
                new BranchDTO{Name = "Marina", Code = "230"}
            };

            response.SetPayload(states);
            return Task.FromResult(response);
        }

        public Task<PayloadResponse<IEnumerable<StateDTO>>> GetStates()
        {
            var response = new PayloadResponse<IEnumerable<StateDTO>>(true);

            var states = new List<StateDTO>()
            {
                new StateDTO{Name = "ABIA", Code = "23"},
                new StateDTO{Name = "ADAMAWA", Code = "04"},
                new StateDTO{Name = "AKWA-IBOM", Code = "01"},
                new StateDTO{Name = "ANAMBRA", Code = "02"},
                new StateDTO{Name = "BAUCHI", Code = "03"},
                new StateDTO{Name = "BAYELSA", Code = "32"},
                new StateDTO{Name = "BENUE", Code = "05"},
                new StateDTO{Name = "BORNO", Code = "06"},
                new StateDTO{Name = "LAGOS", Code = "15"},
            };

            response.SetPayload(states);
            return Task.FromResult(response);
        }
    }
}
