using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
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
        private readonly SystemSettings _systemSettings;
        public CacheProvider(IMemoryCache memoryCache, IOptions<SystemSettings> systemSettings)
        {
            _cache = memoryCache;
            _systemSettings = systemSettings.Value;
        }

        public async Task<IEnumerable<T>> GetOrCreateAsync<T>(string key, Func<Task<IEnumerable<T>>> createItem, int? cacheExpiration = null)
        {
            var cacheEntry = await
               _cache.GetOrCreateAsync(key, entry =>
               {
                   entry.SlidingExpiration = TimeSpan.FromMinutes(cacheExpiration ?? _systemSettings.DefaultCacheExpiry);
                   return  createItem();
               });

            return cacheEntry;
        }

        public async Task<string> GetOrCreateAsync<T>(string key, Func<Task<string>> func, int? cacheExpiration = null)
        {
            var cacheEntry = await
               _cache.GetOrCreateAsync(key, entry =>
               {
                   entry.SlidingExpiration = TimeSpan.FromMinutes(cacheExpiration ?? _systemSettings.DefaultCacheExpiry);
                   return func();
               });

            return cacheEntry;
        }
    }
}
