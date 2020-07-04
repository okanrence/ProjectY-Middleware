using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface ICacheProvider
    {
        Task<IEnumerable<T>> GetOrCreateAsync<T>(string key, Func<Task<IEnumerable<T>>> func, int? cacheExpiration = null);
        Task<string> GetOrCreateAsync<T>(string key, Func<Task<string>> func, int? cacheExpiration = null);
    }
}
