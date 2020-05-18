using System.Threading.Tasks;
using ProjectY.Middleware.Core.Models;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IOnboardingDAO : IBaseConnection
    {
        Task<Onboarding> FindByPhoneNumber(string phoneNumber);
        Task<Onboarding> FindByDevice(string deviceId);
        Task<long> Add(Onboarding onboarding);
        Task Update(Onboarding onboarding);
    }
}