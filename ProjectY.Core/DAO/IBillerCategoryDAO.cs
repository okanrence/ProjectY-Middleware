using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IBillerCategoryDAO
    {
        Task AddMany(IEnumerable<BillerCategory> beneficiary);
        Task<IEnumerable<BillerCategory>> GetAll();
        Task Truncate();
    }
}
