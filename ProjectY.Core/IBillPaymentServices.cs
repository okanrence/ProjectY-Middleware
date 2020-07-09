using MailKit;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IBillPaymentServices
    {
        Task<BasicResponse> RefreshLocalCache();
        Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategoriesAsync();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetAirtimeBillersAsync();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillersAsync(string categoryId);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetBillerProductsAsync(string billerId);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetRecentBillerProductsAsync(string billerId, long userId);
        Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomerAsync(string customerId);
        Task<BasicResponse> PayBillAsync(AuthenticatedBillPayment request, long userId);
        Task<BasicResponse> PaySelfAsync(BillPaymentRequest request, long userId);
        Task<BasicResponse> PayBeneficiaryAsync(BeneficiaryBillPayment request, long userId);
    }
}
