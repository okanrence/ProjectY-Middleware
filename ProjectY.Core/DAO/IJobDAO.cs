using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IJobDAO
    {
        Task<long> Add(Job job);
        Task Update(Job job);
    }
}
