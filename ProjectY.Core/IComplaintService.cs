using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core
{
    public interface IComplaintService
    {
        Task<PayloadResponse<ComplaintStatusResponseDTO>> GetComplaintStatus(ComplaintStatusRequestDTO requestDTO, long userId);
        Task<PayloadResponse<CreateComplaintResponseDTO>> CreateComplaint(CreateComplaintRequestDTO requestDTO, long userId);
        Task<PayloadResponse<IEnumerable<ComplaintDTO>>> GetAllComplaintsAsync(long userId);
        Task<PayloadResponse<IEnumerable<ComplaintDTO>>> GetComplaintsRangeAsync(DateRangeDTO request, long userId);
    }
}
