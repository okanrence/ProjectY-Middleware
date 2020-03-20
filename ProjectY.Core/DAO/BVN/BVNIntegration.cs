using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO.BVN
{
    public class BVNIntegration : IBVNIntegration
    {
        public async Task<string> GetBVN(string bvn)
        {
            return bvn;
        }
    }
}