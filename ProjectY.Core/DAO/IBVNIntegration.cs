using System.Threading.Tasks;
using Services_BVN;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IBVNIntegration
    {
        Task<ValidatorResponse> GetCustomerCredentials(string bvn);
    }
}