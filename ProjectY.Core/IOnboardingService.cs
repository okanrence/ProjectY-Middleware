using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IOnboardingService
    {
        Task<BasicResponse> CompleteOnboarding(CompleteOnboardingRequestDTO request);
    }
}
