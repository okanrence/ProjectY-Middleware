using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
    public interface IBillPaymentsProcessor
    {
        Task<PayloadResponse<string>> GetBillerRevision();
        Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategories();
        Task<PayloadResponse<IEnumerable<BillerDTO>>> GetBillers(int categoryId);
        Task<PayloadResponse<IEnumerable<BillerProductsDTO>>> GetPaymentItems(int billerId);
        Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomer(string customerId);
        Task<PayloadResponse<BillPaymentResponseDTO>> SendPaymentAdvice(BillPaymentRequestDTO request);
    }
}
