using ProjectY.Middleware.Shared.DistributedCache;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface ICacheOptionsProvider
    {
        CacheOptions GetOptions(CacheEnum key);
    }
}
