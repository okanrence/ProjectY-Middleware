using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO.BVN
{
    public interface IBVNIntegration
    {
        Task<string> GetBVN(string bvn);
    }
}