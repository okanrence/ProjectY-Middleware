using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface ITransferDAO : IBaseConnection
    {
        Task<long> Add(Transfer transfer);
        Task AddMany(IEnumerable<Transfer> transfers);
        Task Update(Transfer transfer);
        Task UpdateMany(IEnumerable<Transfer> transfers);
    }
}
