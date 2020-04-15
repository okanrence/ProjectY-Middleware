using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IUserService
    {
        Task<BasicResponse> AddPin(long userId, CreatePinDTO request);
        Task<BasicResponse> GetPinStatus(long userId);
        Task<BasicResponse> ChangePin(long userId, ChangePinDTO request);
        Task<BasicResponse> ChangePassword(long userId, ChangePasswordDTO  request);
        Task<BasicResponse> CompletePinReset(long userId, CompletePinResetDTO request);
        Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinReset(long userId);
        Task<BasicResponse> CompletePasswordReset(CompletePasswordResetDTO request);
        Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordReset(InitiatePasswordResetRequestDTO request);
    }
}
