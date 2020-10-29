using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IUserService
    {
        Task<BasicResponse> AddPinAsync(long userId, CreatePinDTO request);
        Task<BasicResponse> GetPinStatusAsync(long userId);
        Task<BasicResponse> ChangePinAsync(long userId, ChangePinDTO request);
        Task<BasicResponse> ChangePasswordAsync(long userId, ChangePasswordDTO  request);
        Task<BasicResponse> CompletePinResetAsync(long userId, CompletePinResetDTO request);
        Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinResetAsync(long userId);
        Task<BasicResponse> CompletePasswordResetAsync(CompletePasswordResetDTO request);
        Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordResetAsync(InitiatePasswordResetRequestDTO request);
        Task<BasicResponse> CardSecreteQuestionResetAsync(CardSecretQuestionResetRequestDTO request);
        Task<BasicResponse> CompleteSecreteQuestionResetAsync(CompleteSecretQuestionResetRequestDTO request);
        Task<PayloadResponse<IEnumerable<GetDevicesResponseDTO>>> GetDevicesAsync(long userId, string deviceId);
        Task<PayloadResponse<InitiateDeviceActivationResponseDTO>> InitiateDeviceActivationAsync(InitiateDeviceActivationRequestDTO request);
        Task<BasicResponse> CompleteDeviceActivationAsync(CompleteDeviceActivationRequestDTO request);
        Task<PayloadResponse<InitiateDeviceReleaseResponseDTO>> InitiateDeviceReleaseAsync(InitiateDeviceReleaseRequestDTO request, AuthenticatedUserDTO user);
        Task<BasicResponse> CompleteDeviceReleaseAsync(CompleteDeviceReleaseRequestDTO request, AuthenticatedUserDTO user);
        Task<PayloadResponse<QuestionDTO>> GetSecretQuestionAsync(long userId);
        Task<BasicResponse> BvnSecreteQuestionResetAsync(BvnSecretQuestionResetRequestDTO request);
    }
}
