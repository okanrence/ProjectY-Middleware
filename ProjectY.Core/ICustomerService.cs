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

        Task<PayloadResponse<InitiatePasswordResetResponseDTO>> InitiatePasswordReset(
            InitiatePasswordResetRequestDTO request);
    }
}
