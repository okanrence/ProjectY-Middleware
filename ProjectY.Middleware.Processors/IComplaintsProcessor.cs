using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
    public interface IComplaintsProcessor
    {
        Task<PayloadResponse<ComplaintStatusResponse>> GetComplaintStatus(string trackingNumber);
        Task<PayloadResponse<CreateComplaintResponse>> CreateComplaint(CreateComplaintRequest request);

    }
}
