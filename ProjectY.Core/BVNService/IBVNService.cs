using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.BVNService
{
    public interface IBVNService
    {
         Task<ValidatorResponse> ValidateBVN(string bvn);
    }
}