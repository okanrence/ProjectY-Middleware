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
        Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategories();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetAirtimeBillers();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillers(int categoryId);
        Task<PayloadResponse<IEnumerable<BillerProductsDTO>>> GetBillerProducts(int billerId);
        Task<PayloadResponse<IEnumerable<BillerProductsDTO>>> GetRecentBillerProducts(int billerId, long userId);
        Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomer(string customerId);
        Task<BasicResponse> PayBill(AuthenticatedBillPayment request, long userId);
    }
}
