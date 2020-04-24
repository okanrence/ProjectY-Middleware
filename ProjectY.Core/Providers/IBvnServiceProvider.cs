using ProjectY.Middleware.Core.BVNService;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
   public interface IBvnServiceProvider
    {
        Task<ValidatorResponse> ValidateBVN(string bvn);
    }
}
