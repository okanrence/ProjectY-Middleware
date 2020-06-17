using ProjectY.Middleware.Core.ComplaintManagement;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Providers
{
    public interface IComplaintManagementProvider
    {
        Task<PayloadResponse<ComplaintStatusResponseDTO>> GetComplaintStatus(string trackingNumber);
        Task<PayloadResponse<CreateComplaintResponse>> CreateComplaint(CreateComplaintRequestDTO request);

    }
}
