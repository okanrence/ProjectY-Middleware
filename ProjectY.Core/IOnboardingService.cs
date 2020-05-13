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
        Task<PayloadResponse<InitiateOnboardingResponseDTO>> InitiateOnboarding(InitiateOnboardingDTO request);
        Task<PayloadResponse<BvnDetailsDTO>> ValidateBvn(string bvn, string dateOfBirth);
        Task<BasicResponse> CompleteOnboarding(CompleteOnboardingDTO request);
        Task<PayloadResponse<ValidateAccountResponseDTO>> ValidateAccount(ValidateAccountRequestDTO request);
        Task<BasicResponse> UsernameIsAvailable(string username);
    }
}
