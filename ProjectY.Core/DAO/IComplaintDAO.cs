using ProjectY.Middleware.Core.DTOs;
using ProjectY.Middleware.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Core.DAO
{
    public interface IComplaintDAO
    {
        Task<long> Add(Complaint complaint);
        Task Update(Complaint complaint);
        Task<Complaint> Find(Complaint complaint);
    }
}
