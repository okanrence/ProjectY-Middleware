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
        Task<PayloadResponse<IEnumerable<CategoryDTO>>> GetBillerCategories();
        Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillers(string? categoryId = null);
        Task<PayloadResponse<IEnumerable<BillerProductDTO>>> GetPaymentItems(string billerId);
        Task<PayloadResponse<CustomerValidationDTO>> ValidateCustomer(string customerId);
        Task<PayloadResponse<BillPaymentResponseDTO>> SendPaymentAdvice(BillPaymentRequestDTO request);
    }
}
