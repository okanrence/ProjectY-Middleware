using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectY.Middleware.Core.Processors
{
    public interface IBillPaymentsProcessor
    {
        PayloadResponse<IEnumerable<BillerCategoryDTO>> GetBillerCategories();
    }
}
