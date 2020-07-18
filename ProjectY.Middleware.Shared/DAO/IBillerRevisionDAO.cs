using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IBillerRevisionDAO
    {
        Task Add(BillerRevision revision);
        Task<BillerRevision> GetRecent();
    }
}
