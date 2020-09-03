using ProjectY.Middleware.Shared.DistributedCache;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared
{
    public interface ICacheProvider
    {
        Task<T> Get<T>(string key);
        Task Set<T>(string Key, T entity, CacheOptions options);
    }
}
