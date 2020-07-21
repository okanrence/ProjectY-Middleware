using Dapper;
using ProjectY.Middleware.Shared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectY.Middleware.Shared.DAO
{
    public class JobDAO : BaseConnection, IJobDAO
    {
        public JobDAO(IDbConnection connection) : base(connection)
        {

        }

        public async Task<long> Add(Job job)
        {
            string query = @" INSERT INTO Jobs
                                 (UserId,
                                  Data,
                                  Frequency,
                                  JobType,
                                  Status,
                                  ErrorMessage,
                                  PreferredDayOfTheWeek,
                                  PreferredDayOfTheMonth,
                                  NextExecutionDate,
                                  CheckSum, 
                                  CheckSumSalt,
                                  DateCreated)
                                VALUES
                                ( 
                                  @UserId,
                                  @Data,
                                  @Frequency,
                                  @JobType,
                                  @Status,
                                  @ErrorMessage,
                                  @PreferredDayOfTheWeek,
                                  @PreferredDayOfTheMonth,
                                  @NextExecutionDate,
                                  @CheckSum, 
                                  @CheckSumSalt,
                                  @DateCreated
                                );
                                  SELECT SCOPE_IDENTITY()";

            return await _dbConnection.QueryFirstOrDefaultAsync<long>(query, job, UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task<IEnumerable<Job>> GetPendingJobs(JobType jobType, JobStatus jobStatus)
        {
            string query = @"Select * from Jobs
                                WHERE JobType = @jobType and Status = @jobStatus";
          return  await _dbConnection.QueryAsync<Job>(query, new { jobType, jobStatus },
                UnitOfWorkSession?.GetDbTransaction());
        }

        public async Task Update(IEnumerable<Job> jobs)
        {
            var parameters = jobs.Select(u =>
            {
                var tempParams = new DynamicParameters();
                tempParams.Add("@Status", u.Status, DbType.String, ParameterDirection.Input);
                tempParams.Add("@ErrorMessage", u.ErrorMessage, DbType.Int32, ParameterDirection.Input);
                tempParams.Add("@DateUpdated", u.DateUpdated, DbType.String, ParameterDirection.Input);
                tempParams.Add("@Id", u.Id, DbType.String, ParameterDirection.Input);
                return tempParams;
            });
            var token = base.UnitOfWorkSession?.GetDbTransaction();
            string sql = @"UPDATE Jobs
                             SET Status = @Status,
                                 ErrorMessage = @ErrorMessage,
                                 DateUpdated = @DateUpdated
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(sql, parameters, token).ConfigureAwait(false);
        }

        public async Task Update(Job job)
        {
            string query = @"UPDATE Jobs
                             SET Status = @Status,
                                 ErrorMessage = @ErrorMessage,
                                 DateUpdated = @DateUpdated
                                WHERE Id = @Id";
            await _dbConnection.ExecuteAsync(query, new { job.Id, job.Status, job.ErrorMessage, job.DateUpdated},
                UnitOfWorkSession?.GetDbTransaction());
        }
    }
}
