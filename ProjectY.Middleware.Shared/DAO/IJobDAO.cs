using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public interface IJobDAO : IBaseConnection
    {
        Task<long> Add(Job job);
        Task<IEnumerable<Job>> GetPendingJobs(JobType jobType, JobStatus jobStatus);
        Task<IEnumerable<Job>> GetScheduledTransferJobs();
        Task Update(Job job);
        Task Update(IEnumerable<Job> jobs);
    }
}
