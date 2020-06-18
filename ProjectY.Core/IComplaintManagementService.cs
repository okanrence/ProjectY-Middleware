using ProjectY.Middleware.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IComplaintManagementService
    {
        Task<PayloadResponse<ComplaintStatusResponseDTO>> GetComplaintStatus(ComplaintStatusRequestDTO requestDTO, long userId);
        Task<PayloadResponse<CreateComplaintResponseDTO>> CreateComplaint(CreateComplaintRequestDTO requestDTO, long userId);
    }
}
