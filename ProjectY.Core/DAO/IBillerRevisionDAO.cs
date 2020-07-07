using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IBillerRevisionDAO
    {
        Task Add(BillerRevision revision);
        Task<BillerRevision> FindRecent();
    }
}
