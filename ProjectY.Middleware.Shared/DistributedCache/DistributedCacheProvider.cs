using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DistributedCache
{
    public class DistributedCacheProvider : ICacheProvider
    {
        private readonly IDistributedCache _cache;
        private readonly CachingSettings _settings;

        public DistributedCacheProvider(IDistributedCache cache, IOptions<CachingSettings> settings)
        {
            _cache = cache;
            _settings = settings.Value;
        }

        public async Task<T> Get<T>(string key)
        {
            if (!string.IsNullOrEmpty(key))
            {
                byte[] cached_data = await _cache.GetAsync(key);
                if (cached_data != null)
                {
                    // convert to object
                    T item = GetObject<T>(cached_data);
                    return item;
                }
                return default;
            }
            else
            {
                throw new ArgumentNullException("Cache key cannot be null");
            }
        }

        public async Task RefreshCache(string Key)
        {
            if (!string.IsNullOrEmpty(Key))
            {
                await _cache.RefreshAsync(Key);
            }
        }

        public async Task Set<T>(string Key, T entity, CacheOptions option)
        {
            if (entity != null && !string.IsNullOrEmpty(Key))
            {
                byte[] data = GetBytes(entity);
                var options = new DistributedCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(option.AbsoluteExpirySeconds ?? _settings.DefaultAbsoluteExpirySeconds))
                    .SetSlidingExpiration(TimeSpan.FromSeconds(option.SlidingExpirySeconds ?? _settings.DefaultSlidingExpirySeconds));

                await _cache.SetAsync(Key, data, options);
            }
            else
            {
                throw new ArgumentNullException("Set cache cannot have null values");
            }


        }

        private byte[] GetBytes<T>(T obj)
        {
            if (obj == null)
                return null;

            BinaryFormatter bf = new BinaryFormatter();
            using MemoryStream ms = new MemoryStream();
            bf.Serialize(ms, obj);
            return ms.ToArray();

        }

        private T GetObject<T>(byte[] data)
        {
            if (data == null)
                return default;
            BinaryFormatter bf = new BinaryFormatter();
            using MemoryStream ms = new MemoryStream(data);
            object obj = bf.Deserialize(ms);
            return (T)obj;
        }
    }
}
