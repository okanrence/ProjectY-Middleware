using System.Threading.Tasks;
using ProjectY.Middleware.Core.DAO;
using Services_BVN;

namespace ProjectY.Core.Fakes
{
    public class FakeBVNIntegration : IBVNIntegration
    {
        public Task<ValidatorResponse> GetCustomerCredentials(string bvn)
        {
            return Task.FromResult(new ValidatorResponse());
        }
    }
}