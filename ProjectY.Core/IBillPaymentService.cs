using MailKit;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IBillPaymentService
    {
       
        Task<PayloadResponse<IEnumerable<CategoryDTO>>> GetBillerCategoriesAsync();
        Task<PayloadResponse<IEnumerable<AirtimeBillerResponse>>> GetAirtimeBillersAsync();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillersAsync(string categoryId);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetBillerProductsAsync(string billerId);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetRecentBillerProductsAsync(string billerId, long userId);
        Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomerAsync(string customerId);
        Task<PayloadResponse<BillPaymentResponse>> PayBillAsync(AuthenticatedBillPayment request, long userId);
        Task<PayloadResponse<BillPaymentResponse>> BuyAirtimeAsync(AuthenticatedAirtimeRequest request, long userId);
        Task<PayloadResponse<BillPaymentResponse>> PayBeneficiaryAsync(BeneficiaryBillPayment request, long userId);
        Task<PayloadResponse<BillPaymentResponse>> BuySelfAirtimeAsync(AirtimeRequest request, long userId);
        Task<PayloadResponse<BillPaymentResponse>> ScheduledAirtimeAsync(ScheduledAirtimeRequestDTO request, long userId);
        Task<PayloadResponse<BillPaymentResponse>> ScheduledBillPaymentAsync(ScheduledBillPaymentDTO request, long userId);
        Task<PayloadResponse<MultipleAirtimeResponse>> MultipleAirtimeAsync(MultipleAirtimeRequestDTO request, long userId);
        Task<PayloadResponse<MultipleBillPaymentResponse>> MultipleBillPaymentAsync(MultipleBillPaymentRequestDTO request, long userId);


    }
}
