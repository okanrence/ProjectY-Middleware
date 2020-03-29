using System.Threading.Tasks;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core.DTOs;

namespace ProjectY.Core.DAO
{
    public interface IOnboardingDAO
    {
        Task<Onboarding> FindByPhoneNumber(string PhoneNumber);
        Task<long> Add(Onboarding request);
        Task<bool> Update(Onboarding request);
    }
}