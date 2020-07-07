using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IPaymentDAO : IBaseConnection
    {
        Task<long> Add(Payment payment);
        Task Update(Payment payment);
    }
}
