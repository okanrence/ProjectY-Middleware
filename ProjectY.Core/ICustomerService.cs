using ProjectY.Core.DTOs;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ICustomerService
    {
        Task<BasicResponse> AddPin(string PhoneNumber, CreatePinDTO request);
        Task<BasicResponse> GetPinStatus(string PhoneNumber);
        Task<BasicResponse> ChangePassword(string PhoneNumber, ChangePasswordDTO request);
        Task<BasicResponse> ChangePin(string PhoneNumber, ChangePinDTO request);
        Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordReset(
            InitiatePasswordResetRequestDTO request);
        Task<BasicResponse> CompletePasswordReset(CompletePasswordResetDTO request); 
        Task<PayloadResponse<InitiatePinResetResponseDTO>> InitiatePinReset(string PhoneNumber);
        Task<BasicResponse> CompletePinReset(string PhoneNumber, CompletePinResetDTO request);
    }
}
