using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface ITransferBeneficiaryDAO : IBaseConnection
    {
        Task Add(TransferBeneficiary beneficiary);
        Task Deactivate(TransferBeneficiary beneficiary);
        Task<TransferBeneficiary> FindByReference(string beneficiaryReference);
        Task<IEnumerable<TransferBeneficiary>> FindByUserId(long userId);
    }
}
