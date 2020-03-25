 using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IOnboardingService
    {
        Task InitiateOnboarding(InitiatieOnboardingDTO request);
        Task CompleteOnboarding(CompleteOnboardingDTO request);
        Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, DateTime dateOfBirth);

    }
}
