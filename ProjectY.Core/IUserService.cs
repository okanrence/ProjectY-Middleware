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
    }
}
