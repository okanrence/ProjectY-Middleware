using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
   public interface IBvnServiceProvider
    {
        Task<PayloadResponse<BvnDetailsDTO>> GetBvnDetailsAsync(string bvn);
    }
}
