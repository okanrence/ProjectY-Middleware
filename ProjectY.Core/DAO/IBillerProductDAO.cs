using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IBillerProductDAO
    {
        Task AddMany(IEnumerable<BillerProduct> products);
        Task<IEnumerable<BillerProduct>> FindByBiller(string billerId);
        Task Truncate();

    }
}
