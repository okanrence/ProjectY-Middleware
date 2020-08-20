using ProjectY.Middleware.Shared.DTOs;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IComplaintDAO
    {
        Task<long> Add(Complaint complaint);
        Task Update(Complaint complaint);
        Task<Complaint> Find(string trackingNumber);
        Task<IEnumerable<Complaint>> FindByUserId(long userId);
        Task<IEnumerable<Complaint>> FindByDateRange(DateRangeDTO dateRange, long userId);
    }
}
