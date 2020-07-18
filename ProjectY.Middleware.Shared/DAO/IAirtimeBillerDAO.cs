using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IAirtimeBillerDAO
    {
        Task<IEnumerable<AirtimeBiller>> GetAll();
    }
}
