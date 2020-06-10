using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Utilities
{
    public interface ICacheProvider
    {
        Task<IEnumerable<T>> GetOrCreate<T>(string key, Func<Task<IEnumerable<T>>> func);
    }
}
