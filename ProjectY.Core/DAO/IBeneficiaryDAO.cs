using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IBeneficiaryDAO : IBaseConnection
    {
        Task Add(Beneficiary beneficiary);
        Task Deactivate(Beneficiary beneficiary);
        Task<Beneficiary> FindByReference(string beneficiaryReference);
        Task<IEnumerable<Beneficiary>> FindByUserId(long userId);
    }
}
