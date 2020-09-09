using ProjectY.Middleware.Shared.DistributedCache;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.Fakes
{
    public class FakeDistributedCacheProvider : ICacheProvider
    {
        public Task<T> Get<T>(string key)
        {
            return Task.FromResult(default(T));
        }

        public Task Set<T>(string Key, T entity, CacheOptions options)
        {
            return Task.CompletedTask;
        }
    }
}
