using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public class CacheProvider : ICacheProvider
    {
        private readonly IMemoryCache _cache;

        public CacheProvider(IMemoryCache memoryCache)
        {
            _cache = memoryCache;

        }

        public async Task<IEnumerable<T>> GetOrCreateAsync<T>(string key, Func<Task<IEnumerable<T>>> createItem)
        {
            var cacheEntry = await
               _cache.GetOrCreateAsync(key, entry =>
               {
                   entry.SlidingExpiration = TimeSpan.FromDays(30);
                   return  createItem();
               });

            return cacheEntry;
        }

        public async Task<string> GetOrCreateAsync<T>(string key, Func<Task<string>> func)
        {
            var cacheEntry = await
               _cache.GetOrCreateAsync(key, entry =>
               {
                   entry.SlidingExpiration = TimeSpan.FromDays(30);
                   return func();
               });

            return cacheEntry;
        }
    }
}
