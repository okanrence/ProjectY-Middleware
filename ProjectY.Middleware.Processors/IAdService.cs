using ProjectY.Middleware.Processors.AdService;
using ProjectY.Middleware.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Processors
{
   public interface IAdService
    {
        Task<PayloadResponse<RmDetails>> GetStaffDetails(string userName);
    }
   
}
