using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IBillerDAO
    {
        Task AddMany(IEnumerable<Biller> billers);
        Task<IEnumerable<Biller>> FindByCategory(string categoryId);
        Task Truncate();
    }
}
