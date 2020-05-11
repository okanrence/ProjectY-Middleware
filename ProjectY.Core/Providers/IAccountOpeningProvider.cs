using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using USSDAccountOpening.Utilities;

namespace ProjectY.Middleware.Core.Providers
{
   public interface IAccountOpeningProvider
    {
        Task<PayloadResponse<NewAccountDTO>> CreateAccount(string bvn, string mobileNumber, string DateOfBirth);
    }
}
