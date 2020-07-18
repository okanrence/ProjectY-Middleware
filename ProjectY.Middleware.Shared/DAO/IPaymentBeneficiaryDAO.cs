using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IPaymentBeneficiaryDAO : IBaseConnection
    {
        Task Add(PaymentBeneficiary beneficiary);
        Task Deactivate(PaymentBeneficiary beneficiary);
        Task<PaymentBeneficiary> FindByReference(string beneficiaryReference);
        Task<IEnumerable<PaymentBeneficiary>> FindByUserId(long userId);
    }
}
