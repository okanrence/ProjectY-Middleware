using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using USSDAccountOpening.Utilities;

namespace ProjectY.Middleware.Core.Processors
{
   public interface IAccountOpeningProcessor
    {
        Task<PayloadResponse<NewAccountDTO>> CreateAccountAsync(string bvn, string mobileNumber, string DateOfBirth);
    }
}
