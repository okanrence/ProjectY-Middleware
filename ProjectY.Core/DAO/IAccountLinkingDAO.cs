using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IAccountLinkingDAO : IBaseConnection
    {
        Task Add(AccountLinking accountLinking);
        Task<AccountLinking> FindByReference(string reference);
        Task<AccountLinking> FindByAccountNumber(string accountnumber);
        Task<IEnumerable<AccountLinking>> FindByUserId(long userId);
        Task Update(AccountLinking accountLinking);
    }
}
