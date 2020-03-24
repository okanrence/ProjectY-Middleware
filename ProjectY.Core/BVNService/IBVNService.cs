using System.Threading.Tasks;
using Services_BVN;

namespace ProjectY.Core.BVNService
{
    public interface IBVNService
    {
         Task<ValidatorResponse> ValidateBVN(string bvn);
    }
}