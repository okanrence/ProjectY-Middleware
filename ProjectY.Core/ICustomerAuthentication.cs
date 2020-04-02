using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ICustomerAuthentication
    {
        Task<BasicResponse> Login(LoginRequestDTO loginRequestDto);
        Task<BasicResponse> Logout(LogoutRequestDTO logoutRequestDTO);
    }
}
