using ProjectY.Middleware.Core.ComplaintManagement;
using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.Processors
{
    public interface IComplaintsProcessor
    {
        Task<PayloadResponse<ComplaintStatusResponse>> GetComplaintStatus(string trackingNumber);
        Task<PayloadResponse<CreateComplaintResponse>> CreateComplaint(CreateComplaintRequestDTO request);

    }
}
