using ProjectY.Core.DAO;
using ProjectY.Core.Models;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IOnboardingService
    {
        Task<PayloadResponse<long>> InitiateOnboarding(
            Onboarding request);
        Task CompleteOnboarding(CompleteOnboardingDTO request);
        Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth);

    }
}
