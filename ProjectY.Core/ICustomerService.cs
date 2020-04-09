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
        Task<BasicResponse> ChangePin(string PhoneNumber, ChangePinDTO request);
        Task<BasicResponse> ChangePassword(string PhoneNumber, ChangePasswordDTO  request);
    }
}
