using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Providers
{
   public interface IBVNServiceProvider
    {
        string ValidateBVN(string bvn);
    }
}
