using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IAuthenticationService
    {
        Task<PayloadResponse<LoginResponseDTO>> LoginAsync(LoginRequestDTO loginRequestDto);
        Task Logout(string AuthToken);
        Task<PayloadResponse<AuthenticatedUserDTO>> ValidateSessionAsync(string AuthToken);
    }
}
