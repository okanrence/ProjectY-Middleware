using Services_BVN;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
   public interface IBVNServiceProvider
    {
        Task<ValidatorResponse> ValidateBVN(string bvn);
    }
}
