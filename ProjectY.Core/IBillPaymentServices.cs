using MailKit;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IBillPaymentServices
    {
       
        Task<PayloadResponse<IEnumerable<CategoryDTO>>> GetBillerCategoriesAsync();
        Task<PayloadResponse<IEnumerable<AirtimeBillerResponse>>> GetAirtimeBillersAsync();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillersAsync(string categoryId);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetBillerProductsAsync(string billerId);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetRecentBillerProductsAsync(string billerId, long userId);
        Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomerAsync(string customerId);
        Task<BasicResponse> PayBillAsync(AuthenticatedBillPayment request, long userId);
        Task<BasicResponse> BuyAirtimeAsync(AuthenticatedAirtimeRequest request, long userId);
        Task<BasicResponse> PayBeneficiaryAsync(BeneficiaryBillPayment request, long userId);
        Task<BasicResponse> BuySelfAirtimeAsync(AirtimeRequest request, long userId);
    }
}
