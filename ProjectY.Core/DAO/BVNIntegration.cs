using System.Threading.Tasks;
using ProjectY.Core.BVNService;
using Services_BVN;

namespace ProjectY.Middleware.Core.DAO {
    public class BVNIntegration : IBVNIntegration {
        private readonly IBVNService _bvnService;
        public BVNIntegration (IBVNService bvnService) {
            _bvnService = bvnService;
        }

        public async Task<ValidatorResponse> GetCustomerCredentials (string bvn) {
            var ans = await _bvnService.ValidateBVN (bvn);
            return ans;
        }
    }
}