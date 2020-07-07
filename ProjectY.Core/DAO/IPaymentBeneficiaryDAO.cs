using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IPaymentBeneficiaryDAO : IBaseConnection
    {
        Task Add(PaymentBeneficiary beneficiary);
        Task Deactivate(PaymentBeneficiary beneficiary);
        Task<PaymentBeneficiary> FindByReference(string beneficiaryReference);
        Task<IEnumerable<PaymentBeneficiary>> FindByUserId(long userId);
    }
}
