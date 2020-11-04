using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IOnboardingService
    {
        Task<PayloadResponse<InitiateOnboardingResponseDTO>> InitiateOnboardingAsync(InitiateOnboardingRequestDTO request);
        Task<PayloadResponse<BvnDetailsDTO>> ValidateBvnAsync(string bvn, string dateOfBirth);
        Task<BasicResponse> AddPhoto(PhotoDTO request);
        Task<BasicResponse> CompleteOnboardingAsync(CompleteOnboardingDTO request);
        Task<PayloadResponse<ValidateAccountResponseDTO>> ValidateAccountAsync(ValidateAccountRequestDTO request);
        Task<BasicResponse> UsernameIsAvailableAsync(string username);
    }
}
