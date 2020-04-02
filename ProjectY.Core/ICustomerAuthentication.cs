using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ICustomerAuthentication
    {
        Task<PayloadResponse<string>> Login(LoginRequestDTO loginRequestDto);
        Task Logout(string AuthToken);
        Task<PayloadResponse<Session>> ValidateSession(string AuthToken);
    }
}
