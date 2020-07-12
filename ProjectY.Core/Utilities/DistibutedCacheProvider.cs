using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public class DistibutedCacheProvider : ICacheProvider
    {


        private readonly IDistributedCache _cache;
        private readonly SystemSettings _settings;

        public DistibutedCacheProvider(IDistributedCache cache, IOptions<SystemSettings> settings)
        {
            this._cache = cache;
            _settings = settings.Value;
        }

        public async Task<T> GetCached<T>(string Key)
        {
            if (!String.IsNullOrEmpty(Key))
            {
                byte[] cached_data = await _cache.GetAsync(Key);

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
                throw new ArgumentNullException("Cache Key can't be null");
            }
        }

        public async Task RefreshCache(string Key)
        {
            if (!string.IsNullOrEmpty(Key))
            {
                await _cache.RefreshAsync(Key);
            }
        }

        public async Task SetCache<T>(string Key, T entity, int? absoluteExpiration = null)
        {
            if (entity != null && !String.IsNullOrEmpty(Key))
            {
                //convert to byte array
                byte[] data = GetBytes(entity);
                var options = new DistributedCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromDays(5))
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(absoluteExpiration ?? _settings.DefaultCacheExpiration));

                await this._cache.SetAsync(Key, data, options);
            }
            else
            {
                throw new ArgumentNullException("Set Cache can't have null values");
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
