using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IAccountExclusionDAO : IBaseConnection
    {
        Task Add(AccountExclusion AccountExclusion);
        Task Update(AccountExclusion AccountExclusion);
        Task<AccountExclusion> Find(long userId, string accountNumber);
        Task<IEnumerable<AccountExclusion>> Find(long userId);
    }
}
