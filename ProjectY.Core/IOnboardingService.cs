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
        Task<PayloadResponse<string>> InitiateOnboarding(InitiateOnboardingDTO request);
        Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth);
        Task<BasicResponse> CompleteOnboarding(CompleteOnboardingRequestDTO request);
    }
}
