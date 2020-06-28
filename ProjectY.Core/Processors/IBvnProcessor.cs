using ProjectY.Middleware.Core.BVNService;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
   public interface IBvnProcessor
    {
        Task<PayloadResponse<BvnDetailsDTO>> GetBvnDetailsAsync(string bvn);
    }
}
