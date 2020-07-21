using ProjectY.Middleware.Processors.ComplaintManagement;
using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Core.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ProjectY.Middleware.Processors;

namespace ProjectY.Middleware.Bankground.Fakes
{
    public class FakeComplaintManagementProcessor : IComplaintsProcessor
    {
        internal const string _trackingNumber = "FBN-24062029009";
 
        public Task<PayloadResponse<CreateComplaintResponse>> CreateComplaint(CreateComplaintRequest request)
        {
            var response = new PayloadResponse<CreateComplaintResponse>(true);
            var result = new CreateComplaintResponse
            {
                Status = true,
                StatusDescription = "Case successfully created.",
                TrackingNumber = _trackingNumber
            };

            response.SetPayload(result);

            return Task.FromResult(response);
        }

        public Task<PayloadResponse<ComplaintStatusResponse>> GetComplaintStatus(string trackingNumber)
        {
            var response = new PayloadResponse<ComplaintStatusResponse>(true);
            var result = new ComplaintStatusResponse
            {
                IsSuccess = true,
                Status = "Active",
                StatusReason = "In Progress",
            };

            response.SetPayload(result);
            return Task.FromResult(response);      
        }
    }
}
