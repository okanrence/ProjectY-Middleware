using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
    public interface IBillPaymentsProcessor
    {
        Task<PayloadResponse<IEnumerable<BillerCategoryDTO>>> GetBillerCategories();
    }
}
