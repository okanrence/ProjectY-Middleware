using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IFundsTransferDAO : IBaseConnection
    {
        Task<long> Add(FundsTransfer fundsTransfer);
        Task Update(FundsTransfer fundsTransfer);
    }
}
