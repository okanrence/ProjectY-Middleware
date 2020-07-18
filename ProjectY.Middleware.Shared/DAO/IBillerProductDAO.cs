using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IBillerProductDAO
    {
        Task AddMany(IEnumerable<BillerProduct> products);
        Task<IEnumerable<BillerProduct>> FindByBiller(string billerId);
        Task Truncate();

    }
}
