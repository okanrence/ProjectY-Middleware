using System.Threading.Tasks;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IOnboardingDAO : IBaseConnection
    {
        Task<Onboarding> FindByPhoneNumber(string phoneNumber);
        Task<Onboarding> FindByUsername(string username);
        Task<long> Add(Onboarding onboarding);
        Task Update(Onboarding onboarding);
    }
}