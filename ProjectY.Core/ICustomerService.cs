using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface ICustomerService
    {
        Task<BasicResponse> AddPin(CreatePinDTO request);
        Task<BasicResponse> GetPinStatus(string PhoneNumber);
    }
}
