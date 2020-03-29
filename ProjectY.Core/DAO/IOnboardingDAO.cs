using System.Threading.Tasks;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Core.DAO
{
    public interface IOnboardingDAO
    {
        Task<Onboarding> FindByPhoneNumber(string phoneNumber);
        Task<long> Add(Onboarding onboarding);
        Task Update(Onboarding onboarding);
    }
}